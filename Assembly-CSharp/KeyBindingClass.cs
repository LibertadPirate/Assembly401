using System;
using System.Collections.Generic;
using EFT.InputSystem;

// Token: 0x0200137F RID: 4991
public class KeyBindingClass : GClass2408
{
	// Token: 0x06009FA4 RID: 40868 RVA: 0x001E21CF File Offset: 0x001E03CF
	public void method_0(KeyBindingClass.EKeyState nextStateName)
	{
		KeyBindingClass.KeyCombinationState keyCombinationState_ = this.KeyCombinationState_0;
		this.KeyCombinationState_0 = this.KeyCombinationState_1[(int)nextStateName];
		if (keyCombinationState_ != this.KeyCombinationState_0)
		{
			this.KeyCombinationState_0.Enter();
		}
	}

	// Token: 0x17001787 RID: 6023
	// (get) Token: 0x06009FA5 RID: 40869 RVA: 0x001E21F8 File Offset: 0x001E03F8
	// (set) Token: 0x06009FA6 RID: 40870 RVA: 0x001E2200 File Offset: 0x001E0400
	public bool CalculateFullHash
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			if (this.Bool_0 == value)
			{
				return;
			}
			this.Bool_0 = value;
			this.method_1(value);
		}
	}

	// Token: 0x06009FA7 RID: 40871 RVA: 0x004DEF58 File Offset: 0x004DD158
	public KeyBindingClass(EGameKey gameKey, ECommand command, int priority = -1)
	{
		this.GameKey = gameKey;
		this.Ecommand_0 = command;
		base.Priority = priority;
		this.KeyCombinationState_1[0] = new KeyBindingClass.Class1879(this);
		this.KeyCombinationState_1[1] = new KeyBindingClass.Class1869(this);
		this.KeyCombinationState_1[2] = new KeyBindingClass.ContinuousIdlingState(this);
		this.KeyCombinationState_1[3] = new KeyBindingClass.ContinuousPressedState(this);
		this.KeyCombinationState_1[4] = new KeyBindingClass.Class1871(this);
		this.KeyCombinationState_1[5] = new KeyBindingClass.Class1868(this);
		this.KeyCombinationState_1[6] = new KeyBindingClass.Class1880(this);
		this.KeyCombinationState_1[7] = new KeyBindingClass.Class1881(this);
		this.KeyCombinationState_1[8] = new KeyBindingClass.Class1882(this);
		this.KeyCombinationState_1[9] = new KeyBindingClass.Class1878(this);
		this.KeyCombinationState_1[10] = new KeyBindingClass.Class1872(this);
		this.KeyCombinationState_1[11] = new KeyBindingClass.Class1873(this);
		this.KeyCombinationState_1[12] = new KeyBindingClass.Class1874(this);
		this.KeyCombinationState_0 = this.KeyCombinationState_1[0];
	}

	// Token: 0x06009FA8 RID: 40872 RVA: 0x004DF070 File Offset: 0x004DD270
	public void UpdateInput(List<GInterface240> inputKeys, EPressType pressType)
	{
		this.Int_1 = 0;
		this.KeysHash = 0;
		if (inputKeys == null || inputKeys.Count == 0)
		{
			this.InputKeys = Array.Empty<GInterface240>();
			this.KeyCombinationState_0 = new KeyBindingClass.Class1875(this);
			return;
		}
		this.InputKeys = new GInterface240[inputKeys.Count];
		for (int i = 0; i < inputKeys.Count; i++)
		{
			this.InputKeys[i] = inputKeys[i];
			int hashCode = inputKeys[i].GetHashCode();
			if (this.CalculateFullHash)
			{
				this.Int_1 += hashCode;
			}
			if (inputKeys.Count == 1 || !inputKeys[i].IsAxis)
			{
				this.KeysHash += hashCode;
			}
		}
		if (!this.CalculateFullHash)
		{
			this.Int_1 = this.KeysHash;
		}
		this.Type = pressType;
		switch (this.Type)
		{
		case EPressType.Release:
			this.method_0(KeyBindingClass.EKeyState.ReleaseIdling);
			return;
		case EPressType.Continuous:
			this.method_0(KeyBindingClass.EKeyState.ContinuousIdling);
			return;
		case EPressType.Press:
			this.method_0(KeyBindingClass.EKeyState.ClickIdling);
			return;
		case EPressType.DoubleClick:
			this.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
			return;
		default:
			return;
		}
	}

	// Token: 0x06009FA9 RID: 40873 RVA: 0x004DF188 File Offset: 0x004DD388
	public void method_1(bool fullHash)
	{
		if (!fullHash)
		{
			this.Int_1 = this.KeysHash;
			return;
		}
		this.Int_1 = 0;
		foreach (GInterface240 ginterface in this.InputKeys)
		{
			this.Int_1 += ginterface.GetHashCode();
		}
	}

	// Token: 0x06009FAA RID: 40874 RVA: 0x001E221A File Offset: 0x001E041A
	public override ECommand UpdateCommand(float deltaTime)
	{
		return this.KeyCombinationState_0.GetCommand(deltaTime);
	}

	// Token: 0x06009FAB RID: 40875 RVA: 0x001E2228 File Offset: 0x001E0428
	public override int GetInputCount()
	{
		return this.InputKeys.Length;
	}

	// Token: 0x06009FAC RID: 40876 RVA: 0x004DF1D8 File Offset: 0x004DD3D8
	public override bool IsLowerPriority(GClass2408 combination)
	{
		if (combination == this)
		{
			return false;
		}
		if (combination.IsImportant)
		{
			return true;
		}
		KeyBindingClass keyBindingClass = combination as KeyBindingClass;
		if (keyBindingClass == null)
		{
			GClass2409 gclass = combination as GClass2409;
			return (gclass == null || gclass.Modificator != this.GameKey) && base.IsLowerPriority(combination);
		}
		if (keyBindingClass == this)
		{
			return false;
		}
		if (keyBindingClass.Int_1 == this.Int_1)
		{
			return keyBindingClass.Type == EPressType.DoubleClick;
		}
		if (base.Priority == -2)
		{
			return false;
		}
		if (base.Priority > -1 && combination.Priority > -1)
		{
			return base.Priority >= combination.Priority;
		}
		return keyBindingClass.GetInputCount() >= this.GetInputCount();
	}

	// Token: 0x06009FAD RID: 40877 RVA: 0x001E2232 File Offset: 0x001E0432
	public virtual KeyBindingClass Clone()
	{
		return new KeyBindingClass(this.GameKey, this.Ecommand_0, -1)
		{
			DoubleClickTimeout = this.DoubleClickTimeout,
			OnSetKeys = this.OnSetKeys,
			Priority = base.Priority
		};
	}

	// Token: 0x06009FAE RID: 40878 RVA: 0x001E226A File Offset: 0x001E046A
	public override string ToString()
	{
		return string.Format("{0} => [{1}]", this.GameKey, this.Ecommand_0);
	}

	// Token: 0x04008289 RID: 33417
	[NonSerialized]
	public KeyBindingClass.KeyCombinationState KeyCombinationState_0;

	// Token: 0x0400828A RID: 33418
	[NonSerialized]
	public KeyBindingClass.KeyCombinationState[] KeyCombinationState_1 = new KeyBindingClass.KeyCombinationState[Enum.GetValues(typeof(KeyBindingClass.EKeyState)).Length];

	// Token: 0x0400828B RID: 33419
	public float DoubleClickTimeout;

	// Token: 0x0400828C RID: 33420
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400828D RID: 33421
	public readonly EGameKey GameKey;

	// Token: 0x0400828E RID: 33422
	[NonSerialized]
	public ECommand Ecommand_0;

	// Token: 0x0400828F RID: 33423
	public GInterface240[] InputKeys;

	// Token: 0x04008290 RID: 33424
	public EPressType Type = EPressType.Press;

	// Token: 0x04008291 RID: 33425
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008292 RID: 33426
	[NonSerialized]
	public int Int_1;

	// Token: 0x04008293 RID: 33427
	public int KeysHash;

	// Token: 0x04008294 RID: 33428
	public Action<KeyBindingClass, IEnumerable<KeyBindingClass>> OnSetKeys;

	// Token: 0x02002D0D RID: 11533
	public enum EKeyState
	{
		// Token: 0x0400FC84 RID: 64644
		ClickIdling,
		// Token: 0x0400FC85 RID: 64645
		ClickWaitForRelease,
		// Token: 0x0400FC86 RID: 64646
		ContinuousIdling,
		// Token: 0x0400FC87 RID: 64647
		ContinuousPressed,
		// Token: 0x0400FC88 RID: 64648
		LongTapPressed,
		// Token: 0x0400FC89 RID: 64649
		LongTapWaitForRelease,
		// Token: 0x0400FC8A RID: 64650
		ReleaseIdling,
		// Token: 0x0400FC8B RID: 64651
		ReleasePressed,
		// Token: 0x0400FC8C RID: 64652
		ReleaseStuck,
		// Token: 0x0400FC8D RID: 64653
		DoubleClickIdling,
		// Token: 0x0400FC8E RID: 64654
		WaitingForFirstRelease,
		// Token: 0x0400FC8F RID: 64655
		WaitingForSecondPress,
		// Token: 0x0400FC90 RID: 64656
		WaitingForSecondRelease
	}

	// Token: 0x02002D0E RID: 11534
	public abstract class KeyCombinationState
	{
		// Token: 0x0601328F RID: 78479
		public abstract ECommand GetCommand(float deltaTime);

		// Token: 0x06013290 RID: 78480 RVA: 0x002480E4 File Offset: 0x002462E4
		public virtual void Enter()
		{
		}

		// Token: 0x06013291 RID: 78481 RVA: 0x002480E6 File Offset: 0x002462E6
		public KeyCombinationState(KeyBindingClass keyCombination)
		{
			this.KeyCombination = keyCombination;
		}

		// Token: 0x06013292 RID: 78482 RVA: 0x002480F5 File Offset: 0x002462F5
		public virtual ECommand GetCommandInternal()
		{
			return this.KeyCombination.Ecommand_0;
		}

		// Token: 0x06013293 RID: 78483 RVA: 0x006B6AC4 File Offset: 0x006B4CC4
		public void HandleKeys(bool justForThisFrame)
		{
			foreach (GInterface240 ginterface in this.KeyCombination.InputKeys)
			{
				ginterface.InUseBy = this.KeyCombination;
				if (justForThisFrame)
				{
					ginterface.ReleaseNextFrame = true;
				}
			}
		}

		// Token: 0x06013294 RID: 78484 RVA: 0x006B6B08 File Offset: 0x006B4D08
		public void HandleNotUsedKeys(bool justForThisFrame)
		{
			foreach (GInterface240 ginterface in this.KeyCombination.InputKeys)
			{
				ginterface.InUseBy = this.KeyCombination;
				if (justForThisFrame)
				{
					ginterface.ReleaseNextFrame = true;
				}
			}
		}

		// Token: 0x06013295 RID: 78485 RVA: 0x006B6B4C File Offset: 0x006B4D4C
		public void UnhandleKeys(EKeyPress? restoreValue = null)
		{
			foreach (GInterface240 ginterface in this.KeyCombination.InputKeys)
			{
				if (ginterface.InUseBy == this.KeyCombination)
				{
					ginterface.InUseBy = null;
				}
				if (restoreValue != null)
				{
					ginterface.Press = restoreValue.Value;
				}
			}
		}

		// Token: 0x06013296 RID: 78486 RVA: 0x006B6BA4 File Offset: 0x006B4DA4
		public bool GetKeysStatus(out EKeyPress keysStatus)
		{
			keysStatus = EKeyPress.Hold;
			bool flag = true;
			foreach (GInterface240 ginterface in this.KeyCombination.InputKeys)
			{
				if (ginterface.ReleaseNextFrame && (ginterface.InUseBy == null || ginterface.InUseBy.Order >= this.KeyCombination.Order))
				{
					ginterface.InUseBy = null;
					ginterface.ReleaseNextFrame = false;
				}
				if (flag && ginterface.InUseBy != null && this.KeyCombination.IsLowerPriority(ginterface.InUseBy))
				{
					flag = false;
				}
				keysStatus = GClass2408.MergeMatrix[(int)keysStatus, (int)ginterface.Press];
			}
			return flag;
		}

		// Token: 0x0400FC91 RID: 64657
		[NonSerialized]
		public KeyBindingClass KeyCombination;
	}

	// Token: 0x02002D0F RID: 11535
	public abstract class Class1867 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x06013297 RID: 78487 RVA: 0x00248102 File Offset: 0x00246302
		public Class1867(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x06013298 RID: 78488
		public abstract KeyBindingClass.EKeyState vmethod_0();

		// Token: 0x06013299 RID: 78489 RVA: 0x006B6C40 File Offset: 0x006B4E40
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			bool keysStatus = base.GetKeysStatus(out ekeyPress);
			if (ekeyPress != EKeyPress.Hold)
			{
				if (keysStatus)
				{
					base.HandleKeys(true);
				}
				else
				{
					base.UnhandleKeys(null);
				}
				this.KeyCombination.method_0(this.vmethod_0());
			}
			else if (keysStatus)
			{
				base.HandleKeys(false);
			}
			return ECommand.None;
		}
	}

	// Token: 0x02002D10 RID: 11536
	public abstract class Class1870 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x0601329A RID: 78490 RVA: 0x0024810B File Offset: 0x0024630B
		public Class1870(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x0601329B RID: 78491 RVA: 0x00248114 File Offset: 0x00246314
		public bool method_0(float deltaTime)
		{
			this.KeyCombination.Float_0 -= deltaTime;
			return this.KeyCombination.Float_0 <= 0f;
		}
	}

	// Token: 0x02002D11 RID: 11537
	public class Class1875 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x0601329C RID: 78492 RVA: 0x0024813E File Offset: 0x0024633E
		public Class1875(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x0601329D RID: 78493 RVA: 0x00248147 File Offset: 0x00246347
		public override ECommand GetCommand(float deltaTime)
		{
			return ECommand.None;
		}
	}

	// Token: 0x02002D12 RID: 11538
	public class ContinuousIdlingState : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x0601329E RID: 78494 RVA: 0x0024814A File Offset: 0x0024634A
		public ContinuousIdlingState(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x0601329F RID: 78495 RVA: 0x00248153 File Offset: 0x00246353
		public override ECommand GetCommand(float deltaTime)
		{
			if (!this.CanProcess())
			{
				return ECommand.None;
			}
			base.HandleKeys(false);
			this.KeyCombination.method_0(KeyBindingClass.EKeyState.LongTapPressed);
			return ECommand.None;
		}

		// Token: 0x060132A0 RID: 78496 RVA: 0x006B6C94 File Offset: 0x006B4E94
		public bool CanProcess()
		{
			EKeyPress ekeyPress;
			return base.GetKeysStatus(out ekeyPress) && (ekeyPress == EKeyPress.Down || ekeyPress == EKeyPress.Hold);
		}
	}

	// Token: 0x02002D13 RID: 11539
	public class ContinuousPressedState : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132A1 RID: 78497 RVA: 0x00248173 File Offset: 0x00246373
		public ContinuousPressedState(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132A2 RID: 78498 RVA: 0x006B6CB8 File Offset: 0x006B4EB8
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			if (base.GetKeysStatus(out ekeyPress) && ekeyPress == EKeyPress.Hold)
			{
				base.HandleKeys(false);
				return ECommand.None;
			}
			base.UnhandleKeys(null);
			this.KeyCombination.method_0(KeyBindingClass.EKeyState.ContinuousIdling);
			return this.GetCommandInternal();
		}
	}

	// Token: 0x02002D14 RID: 11540
	public class Class1871 : KeyBindingClass.Class1870
	{
		// Token: 0x060132A3 RID: 78499 RVA: 0x0024817C File Offset: 0x0024637C
		public Class1871(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132A4 RID: 78500 RVA: 0x006B6D00 File Offset: 0x006B4F00
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			if (base.GetKeysStatus(out ekeyPress))
			{
				if (ekeyPress == EKeyPress.Hold)
				{
					base.HandleKeys(false);
					if (base.method_0(deltaTime))
					{
						this.KeyCombination.method_0(KeyBindingClass.EKeyState.LongTapWaitForRelease);
						return this.GetCommandInternal();
					}
					return ECommand.None;
				}
			}
			base.UnhandleKeys(null);
			this.KeyCombination.method_0(KeyBindingClass.EKeyState.ContinuousIdling);
			return ECommand.None;
		}

		// Token: 0x060132A5 RID: 78501 RVA: 0x00248185 File Offset: 0x00246385
		public override void Enter()
		{
			this.KeyCombination.Float_0 = this.KeyCombination.DoubleClickTimeout;
		}
	}

	// Token: 0x02002D15 RID: 11541
	public class Class1868 : KeyBindingClass.Class1867
	{
		// Token: 0x060132A6 RID: 78502 RVA: 0x0024819D File Offset: 0x0024639D
		public Class1868(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132A7 RID: 78503 RVA: 0x002481A6 File Offset: 0x002463A6
		public override KeyBindingClass.EKeyState vmethod_0()
		{
			return KeyBindingClass.EKeyState.ContinuousIdling;
		}
	}

	// Token: 0x02002D16 RID: 11542
	public class Class1878 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132A8 RID: 78504 RVA: 0x002481A9 File Offset: 0x002463A9
		public Class1878(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132A9 RID: 78505 RVA: 0x006B6D60 File Offset: 0x006B4F60
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			if (base.GetKeysStatus(out ekeyPress))
			{
				if (ekeyPress == EKeyPress.Down)
				{
					base.HandleKeys(false);
					this.KeyCombination.method_0(KeyBindingClass.EKeyState.WaitingForFirstRelease);
					return ECommand.None;
				}
			}
			return ECommand.None;
		}
	}

	// Token: 0x02002D17 RID: 11543
	public class Class1872 : KeyBindingClass.Class1870
	{
		// Token: 0x060132AA RID: 78506 RVA: 0x002481B2 File Offset: 0x002463B2
		public Class1872(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132AB RID: 78507 RVA: 0x006B6D94 File Offset: 0x006B4F94
		public override ECommand GetCommand(float deltaTime)
		{
			if (base.method_0(deltaTime))
			{
				base.UnhandleKeys(new EKeyPress?(EKeyPress.Down));
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			EKeyPress ekeyPress;
			if (!base.GetKeysStatus(out ekeyPress))
			{
				base.UnhandleKeys(null);
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			base.HandleKeys(false);
			if (ekeyPress == EKeyPress.Up)
			{
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.WaitingForSecondPress);
			}
			return ECommand.None;
		}

		// Token: 0x060132AC RID: 78508 RVA: 0x002481BB File Offset: 0x002463BB
		public override void Enter()
		{
			this.KeyCombination.Float_0 = this.KeyCombination.DoubleClickTimeout;
		}
	}

	// Token: 0x02002D18 RID: 11544
	public class Class1873 : KeyBindingClass.Class1870
	{
		// Token: 0x060132AD RID: 78509 RVA: 0x002481D3 File Offset: 0x002463D3
		public Class1873(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132AE RID: 78510 RVA: 0x006B6E08 File Offset: 0x006B5008
		public override ECommand GetCommand(float deltaTime)
		{
			if (base.method_0(deltaTime))
			{
				base.UnhandleKeys(new EKeyPress?(EKeyPress.Down));
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			EKeyPress ekeyPress;
			if (!base.GetKeysStatus(out ekeyPress))
			{
				base.UnhandleKeys(null);
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			base.HandleKeys(false);
			if (ekeyPress == EKeyPress.Down)
			{
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.WaitingForSecondRelease);
			}
			return ECommand.None;
		}
	}

	// Token: 0x02002D19 RID: 11545
	public class Class1874 : KeyBindingClass.Class1870
	{
		// Token: 0x060132AF RID: 78511 RVA: 0x002481DC File Offset: 0x002463DC
		public Class1874(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132B0 RID: 78512 RVA: 0x006B6E7C File Offset: 0x006B507C
		public override ECommand GetCommand(float deltaTime)
		{
			if (base.method_0(deltaTime))
			{
				base.UnhandleKeys(new EKeyPress?(EKeyPress.Down));
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			EKeyPress ekeyPress;
			if (!base.GetKeysStatus(out ekeyPress))
			{
				base.UnhandleKeys(null);
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return ECommand.None;
			}
			if (ekeyPress == EKeyPress.Up)
			{
				base.HandleKeys(true);
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.DoubleClickIdling);
				return this.GetCommandInternal();
			}
			base.HandleKeys(false);
			return ECommand.None;
		}
	}

	// Token: 0x02002D1A RID: 11546
	public class Class1879 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132B1 RID: 78513 RVA: 0x002481E5 File Offset: 0x002463E5
		public Class1879(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132B2 RID: 78514 RVA: 0x006B6EFC File Offset: 0x006B50FC
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			if (base.GetKeysStatus(out ekeyPress))
			{
				if (ekeyPress == EKeyPress.Down)
				{
					base.HandleKeys(false);
					this.KeyCombination.method_0(KeyBindingClass.EKeyState.ClickWaitForRelease);
					return this.GetCommandInternal();
				}
			}
			return ECommand.None;
		}
	}

	// Token: 0x02002D1B RID: 11547
	public class Class1869 : KeyBindingClass.Class1867
	{
		// Token: 0x060132B3 RID: 78515 RVA: 0x002481EE File Offset: 0x002463EE
		public Class1869(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132B4 RID: 78516 RVA: 0x002481F7 File Offset: 0x002463F7
		public override KeyBindingClass.EKeyState vmethod_0()
		{
			return KeyBindingClass.EKeyState.ClickIdling;
		}
	}

	// Token: 0x02002D1C RID: 11548
	public class Class1880 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132B5 RID: 78517 RVA: 0x002481FA File Offset: 0x002463FA
		public Class1880(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132B6 RID: 78518 RVA: 0x006B6F34 File Offset: 0x006B5134
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			bool keysStatus = base.GetKeysStatus(out ekeyPress);
			if (ekeyPress != EKeyPress.Down && ekeyPress != EKeyPress.Hold)
			{
				return ECommand.None;
			}
			if (keysStatus)
			{
				base.HandleKeys(false);
			}
			this.KeyCombination.method_0(KeyBindingClass.EKeyState.ReleasePressed);
			return ECommand.None;
		}
	}

	// Token: 0x02002D1D RID: 11549
	public class Class1881 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132B7 RID: 78519 RVA: 0x00248203 File Offset: 0x00246403
		public Class1881(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132B8 RID: 78520 RVA: 0x006B6F6C File Offset: 0x006B516C
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			bool keysStatus = base.GetKeysStatus(out ekeyPress);
			EKeyPress ekeyPress2 = ekeyPress;
			if (ekeyPress2 != EKeyPress.Hold)
			{
				if (ekeyPress2 == EKeyPress.Up)
				{
					this.KeyCombination.method_0(KeyBindingClass.EKeyState.ReleaseIdling);
					if (!keysStatus)
					{
						return ECommand.None;
					}
					base.HandleKeys(true);
					return this.GetCommandInternal();
				}
			}
			else if (keysStatus)
			{
				base.HandleKeys(false);
			}
			else
			{
				foreach (GInterface240 ginterface in this.KeyCombination.InputKeys)
				{
					if (ginterface.InUseBy != null)
					{
						KeyBindingClass keyBindingClass = ginterface.InUseBy as KeyBindingClass;
						if (keyBindingClass != null)
						{
							if (keyBindingClass.Int_1 == this.KeyCombination.Int_1)
							{
								goto IL_89;
							}
						}
						base.UnhandleKeys(null);
						this.KeyCombination.method_0(KeyBindingClass.EKeyState.ReleaseStuck);
						return ECommand.None;
					}
					IL_89:;
				}
				base.UnhandleKeys(null);
			}
			return ECommand.None;
		}
	}

	// Token: 0x02002D1E RID: 11550
	public class Class1882 : KeyBindingClass.KeyCombinationState
	{
		// Token: 0x060132B9 RID: 78521 RVA: 0x0024820C File Offset: 0x0024640C
		public Class1882(KeyBindingClass keyCombination) : base(keyCombination)
		{
		}

		// Token: 0x060132BA RID: 78522 RVA: 0x006B7040 File Offset: 0x006B5240
		public override ECommand GetCommand(float deltaTime)
		{
			EKeyPress ekeyPress;
			base.GetKeysStatus(out ekeyPress);
			if (ekeyPress == EKeyPress.Up)
			{
				this.KeyCombination.method_0(KeyBindingClass.EKeyState.ReleaseIdling);
			}
			return ECommand.None;
		}
	}
}
