using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace WarframeMod.Code.Powers.Buff;

public sealed class ShieldData
{
    private int _shield;
    private int _maxShield;
    private int _recharge;

    public int TotalShield {
        get {
            return _shield;
        }
        set {
            _shield = Math.Max(0, Math.Min(value, int.MaxValue));
        }
    }

    public int ShieldCapacity {
        get {
            return _maxShield;
        }
        set {
            _maxShield = Math.Max(0, Math.Min(value, int.MaxValue));
        }
    }

    public int ShieldRecharge {
        get {
            return _recharge;
        }
        set {
            _recharge = Math.Max(0, Math.Min(value, int.MaxValue));
        }
    
    }
    public int NormalShield => Math.Min(TotalShield, ShieldCapacity);
    public int OverShield => Math.Max(0, TotalShield - ShieldCapacity);

    public ShieldData(int total = 0, int capacity = 0, int recharge = 0)
    {
        TotalShield = total;
        ShieldCapacity = capacity;
        ShieldRecharge = recharge;
    }
}

public sealed class ShieldPower : WarframeModPower
{
	private class Data(int total = 0, int capacity = 0, int recharge = 0)
    {
        public ShieldData shield = new(total, capacity, recharge);
    }

    protected override object InitInternalData()
	{
		return new Data();
	}

    public event Action<ShieldPower, ShieldData, ShieldData>? OnShieldChanged;
    public event Action<ShieldPower, int, Creature?, CardModel?>? OnShieldDamaged;

    private readonly record struct PendingShieldLoss(int Absorbed, Creature? Dealer, CardModel? CardSource);
    private readonly Stack<PendingShieldLoss> _pendingShieldLosses = new();
    private int _dryRunPushCount;
    private bool _expectingRealPass;

    public static async Task ApplyShield(Creature target, int total, int capacity, int recharge, Creature? applier, CardModel? cardSource, bool allowNull = true)
    {
        ShieldPower? shield = target.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.ModifyShield(total, capacity, recharge);
        }
        else if (allowNull)
        {
            shield = await PowerCmd.Apply<ShieldPower>(new ThrowingPlayerChoiceContext(), target, 1m, applier, cardSource);
            shield.SetShield(new ShieldData(total, capacity, recharge));
        }
    }

    public ShieldData GetShield()
    {
        return GetInternalData<Data>().shield;
    }

    public void SetShield(ShieldData shield)
    {
        ShieldData oldShield = GetShield();
        GetInternalData<Data>().shield = shield;
        InvokeDisplayAmountChanged();
		Owner.InvokePowerModified(this, 0, false);
        OnShieldChanged?.Invoke(this, oldShield, shield);
    }

    public void ModifyShield(int total, int capacity, int recharge)
    {
        ShieldData shield = GetShield();
        ShieldData oldShield = new(shield.TotalShield, shield.ShieldCapacity, shield.ShieldRecharge);
        shield.TotalShield += total;
        shield.ShieldCapacity += capacity;
        shield.ShieldRecharge += recharge;
        InvokeDisplayAmountChanged();
		Owner.InvokePowerModified(this, 0, false);
        OnShieldChanged?.Invoke(this, oldShield, shield);
    }

    public void DamageShield(int amount, Creature? applier = null, CardModel? cardSource = null)
    {
        int actual = Math.Min(Math.Max(0, amount), TotalShield);
        if (actual > 0)
        {
            Flash();
        }
        ModifyShield(-amount, 0, 0);
        OnShieldDamaged?.Invoke(this, actual, applier, cardSource);
    }

    public void RechargeShield()
    {
        ShieldData shield = GetShield();
        if(shield.TotalShield >= shield.ShieldCapacity)
        {
            return;
        }
        ModifyShield(Math.Min(shield.ShieldRecharge, shield.ShieldCapacity - shield.TotalShield), 0, 0);
    }

    public int TotalShield => GetShield().TotalShield;
    public int ShieldCapacity => GetShield().ShieldCapacity;
    public int ShieldRecharge => GetShield().ShieldRecharge;
    public int NormalShield => GetShield().NormalShield;
    public int OverShield => GetShield().OverShield;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override int DisplayAmount => GetShield().TotalShield;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		GetExtraHoverTip()
	];

	protected override HoverTip GetExtraHoverTip()
	{
		StringBuilder stringBuilder = new();
		LocString locString = ExtraDescription;
		locString.Add("TotalShield", TotalShield);
        locString.Add("ShieldCapacity", ShieldCapacity);
        locString.Add("ShieldRecharge", ShieldRecharge);
        locString.Add("NormalShield", NormalShield);
        locString.Add("OverShield", OverShield);
        locString.Add("OwnerName", base.Owner.Name);
        locString.Add("OwnerIsMe", LocalContext.IsMe(base.Owner));
		DynamicVars.AddTo(locString);
		stringBuilder.Append(locString.GetFormattedText());
		return new HoverTip(this, stringBuilder.ToString(), true);
	}

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
    {
        bool isRealPass = false;
        if (timing == DamagePreviewTiming.None)
        {
            isRealPass = _expectingRealPass;
            _expectingRealPass = false;
        }

        if (target != base.Owner || TotalShield <= 0 || amount <= 0m || props.HasFlag(ValueProp.Unblockable))
        {
            return amount;
        }

        int truncatedAmount = (int)Math.Min(decimal.Truncate(amount), int.MaxValue);
        int absorbed = Math.Min(TotalShield, truncatedAmount);
        if (absorbed <= 0)
        {
            return amount;
        }

        if (timing == DamagePreviewTiming.None)
        {
            _pendingShieldLosses.Push(new PendingShieldLoss(absorbed, dealer, cardSource));
            if (!isRealPass)
            {
                _dryRunPushCount++;
            }
        }
        return amount - absorbed;
    }

    public override Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        for (int i = 0; i < _dryRunPushCount && _pendingShieldLosses.Count > 0; i++)
        {
            _pendingShieldLosses.Pop();
        }
        _dryRunPushCount = 0;
        _expectingRealPass = true;
        return Task.CompletedTask;
    }

    public override Task AfterModifyingHpLostAfterOsty()
    {
        if (_pendingShieldLosses.Count == 0)
        {
            return Task.CompletedTask;
        }

        PendingShieldLoss pending = _pendingShieldLosses.Pop();
        ModifyShield(-pending.Absorbed, 0, 0);
        Flash();
        OnShieldDamaged?.Invoke(this, pending.Absorbed, pending.Dealer, pending.CardSource);
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        _pendingShieldLosses.Clear();
        _dryRunPushCount = 0;
        _expectingRealPass = false;
        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (participants.Contains(base.Owner) && base.Owner.IsAlive)
        {
            RechargeShield();
        }
        return Task.CompletedTask;        
    }
}
