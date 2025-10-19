using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02001681 RID: 5761
public class GClass2728 : GInterface307
{
	// Token: 0x140002EC RID: 748
	// (add) Token: 0x0600B693 RID: 46739 RVA: 0x00522708 File Offset: 0x00520908
	// (remove) Token: 0x0600B694 RID: 46740 RVA: 0x00522740 File Offset: 0x00520940
	public event Action OnInteractionForceResetEvent
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002ED RID: 749
	// (add) Token: 0x0600B695 RID: 46741 RVA: 0x00522778 File Offset: 0x00520978
	// (remove) Token: 0x0600B696 RID: 46742 RVA: 0x005227B0 File Offset: 0x005209B0
	public event Action<byte> OnInteractionNeededPlayEvent
	{
		[CompilerGenerated]
		add
		{
			Action<byte> action = this.action_1;
			Action<byte> action2;
			do
			{
				action2 = action;
				Action<byte> value2 = (Action<byte>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<byte>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<byte> action = this.action_1;
			Action<byte> action2;
			do
			{
				action2 = action;
				Action<byte> value2 = (Action<byte>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<byte>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002EE RID: 750
	// (add) Token: 0x0600B697 RID: 46743 RVA: 0x005227E8 File Offset: 0x005209E8
	// (remove) Token: 0x0600B698 RID: 46744 RVA: 0x00522820 File Offset: 0x00520A20
	public event Action<GStruct326> OnInteractionStatusChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GStruct326> action = this.action_2;
			Action<GStruct326> action2;
			do
			{
				action2 = action;
				Action<GStruct326> value2 = (Action<GStruct326>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GStruct326>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GStruct326> action = this.action_2;
			Action<GStruct326> action2;
			do
			{
				action2 = action;
				Action<GStruct326> value2 = (Action<GStruct326>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GStruct326>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001D02 RID: 7426
	// (get) Token: 0x0600B699 RID: 46745 RVA: 0x001F045D File Offset: 0x001EE65D
	public bool CanInteract
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17001D03 RID: 7427
	// (get) Token: 0x0600B69A RID: 46746 RVA: 0x001F0465 File Offset: 0x001EE665
	public bool IsScheduleDenied
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x17001D04 RID: 7428
	// (get) Token: 0x0600B69B RID: 46747 RVA: 0x001F046D File Offset: 0x001EE66D
	public bool IsInteractionPlaying
	{
		get
		{
			return this.Queue_0.Count != 0 || this.Einteraction_0 > EInteraction.None;
		}
	}

	// Token: 0x0600B69C RID: 46748 RVA: 0x00522858 File Offset: 0x00520A58
	public GClass2728(GInterface311[] behaviours)
	{
		this.Bool_0 = true;
		this.Ginterface311_0 = behaviours;
		this.method_5();
		this.method_4();
	}

	// Token: 0x0600B69D RID: 46749 RVA: 0x00522A9C File Offset: 0x00520C9C
	public void SetInteraction(EInteraction interaction)
	{
		if (this.Bool_1)
		{
			return;
		}
		GStruct327? instruction = null;
		foreach (GClass2729 gclass in this.List_0)
		{
			if (gclass.HasInteraction(interaction))
			{
				instruction = new GStruct327?(gclass.HandleInteraction(interaction));
				break;
			}
		}
		this.method_2(instruction);
	}

	// Token: 0x0600B69E RID: 46750 RVA: 0x00522B1C File Offset: 0x00520D1C
	public bool method_0(EInteraction interaction)
	{
		foreach (GClass2729 gclass in this.List_0)
		{
			if (gclass.HasInteraction(interaction) && gclass.EncapsulatedStates[interaction].Instruction.IsOperation)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600B69F RID: 46751 RVA: 0x00522B94 File Offset: 0x00520D94
	public void ForceReset()
	{
		this.Bool_1 = false;
		this.Bool_0 = true;
		this.Bool_2 = true;
		this.method_1();
		if (!this.method_0(this.Einteraction_0) && this.Einteraction_0 != EInteraction.None)
		{
			this.Einteraction_0 = EInteraction.None;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x0600B6A0 RID: 46752 RVA: 0x00522BEC File Offset: 0x00520DEC
	public void method_1()
	{
		this.Queue_1.Clear();
		foreach (EInteraction einteraction in this.Queue_0)
		{
			if (this.method_0(einteraction))
			{
				this.Queue_1.Enqueue(einteraction);
			}
		}
		this.Queue_0.Clear();
		foreach (EInteraction item in this.Queue_1)
		{
			this.Queue_0.Enqueue(item);
		}
	}

	// Token: 0x0600B6A1 RID: 46753 RVA: 0x001F0487 File Offset: 0x001EE687
	public void Dispose()
	{
		this.method_6();
	}

	// Token: 0x0600B6A2 RID: 46754 RVA: 0x00522CAC File Offset: 0x00520EAC
	public void method_2(GStruct327? instruction)
	{
		if (instruction == null)
		{
			return;
		}
		if (instruction.Value.ResetQueue)
		{
			this.method_1();
		}
		if (instruction.Value.DenySchedule)
		{
			this.Bool_1 = true;
		}
		if (instruction.Value.Forced)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
		}
		this.Queue_0.Enqueue(instruction.Value.Interaction);
		if (this.Bool_0)
		{
			this.Nullable_0 = instruction;
			this.method_8();
		}
	}

	// Token: 0x0600B6A3 RID: 46755 RVA: 0x00522D38 File Offset: 0x00520F38
	public byte method_3(EInteraction interaction)
	{
		byte result;
		if (this.Dictionary_0.TryGetKey(interaction, out result))
		{
			return result;
		}
		return 0;
	}

	// Token: 0x0600B6A4 RID: 46756 RVA: 0x00522D58 File Offset: 0x00520F58
	public void method_4()
	{
		foreach (GInterface311 ginterface in this.Ginterface311_0)
		{
			using (List<GClass2729>.Enumerator enumerator = this.List_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass2738 encapsulatedState;
					if (enumerator.Current.EncapsulatedStates.TryGetValue(ginterface.Interaction, out encapsulatedState))
					{
						ginterface.EncapsulatedState = encapsulatedState;
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600B6A5 RID: 46757 RVA: 0x00522DDC File Offset: 0x00520FDC
	public void method_5()
	{
		foreach (GClass2729 gclass in this.List_0)
		{
			foreach (KeyValuePair<EInteraction, GClass2738> keyValuePair in gclass.EncapsulatedStates)
			{
				keyValuePair.Value.OnChangeInteractionStatusEvent += this.method_7;
			}
		}
	}

	// Token: 0x0600B6A6 RID: 46758 RVA: 0x00522E7C File Offset: 0x0052107C
	public void method_6()
	{
		foreach (GClass2729 gclass in this.List_0)
		{
			foreach (KeyValuePair<EInteraction, GClass2738> keyValuePair in gclass.EncapsulatedStates)
			{
				keyValuePair.Value.OnChangeInteractionStatusEvent -= this.method_7;
			}
		}
	}

	// Token: 0x0600B6A7 RID: 46759 RVA: 0x001F048F File Offset: 0x001EE68F
	public void method_7(GStruct326 callback)
	{
		Action<GStruct326> action = this.action_2;
		if (action != null)
		{
			action(callback);
		}
		if (callback.Status == EInteractionStatus.Finished)
		{
			this.Nullable_0 = null;
			this.method_8();
		}
	}

	// Token: 0x0600B6A8 RID: 46760 RVA: 0x00522F1C File Offset: 0x0052111C
	public void method_8()
	{
		if (this.Queue_0.Count == 0)
		{
			this.Bool_0 = true;
			this.Bool_1 = false;
			this.Einteraction_0 = EInteraction.None;
			this.Bool_2 = false;
			return;
		}
		this.Bool_0 = false;
		this.Einteraction_0 = this.Queue_0.Dequeue();
		byte obj = this.method_3(this.Einteraction_0);
		Action<byte> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(obj);
	}

	// Token: 0x040092A4 RID: 37540
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040092A5 RID: 37541
	[CompilerGenerated]
	private Action<byte> action_1;

	// Token: 0x040092A6 RID: 37542
	[CompilerGenerated]
	private Action<GStruct326> action_2;

	// Token: 0x040092A7 RID: 37543
	[NonSerialized]
	public GInterface311[] Ginterface311_0;

	// Token: 0x040092A8 RID: 37544
	[NonSerialized]
	public Dictionary<byte, EInteraction> Dictionary_0 = new Dictionary<byte, EInteraction>
	{
		{
			0,
			EInteraction.None
		},
		{
			1,
			EInteraction.ThereGesture
		},
		{
			2,
			EInteraction.HoldGesture
		},
		{
			3,
			EInteraction.FriendlyGesture
		},
		{
			4,
			EInteraction.GetOffGesture
		},
		{
			5,
			EInteraction.OkGesture
		},
		{
			6,
			EInteraction.NoGesture
		},
		{
			7,
			EInteraction.ComeWithMeGesture
		},
		{
			8,
			EInteraction.TakeItem
		},
		{
			9,
			EInteraction.DropItem
		},
		{
			10,
			EInteraction.DropBackpack
		},
		{
			11,
			EInteraction.NightVisionOnGear
		},
		{
			12,
			EInteraction.NightVisionOffGear
		},
		{
			13,
			EInteraction.FaceshieldOnGear
		},
		{
			14,
			EInteraction.FaceshieldOffGear
		},
		{
			15,
			EInteraction.HelmetRailGear
		},
		{
			16,
			EInteraction.PushHingeLeft
		},
		{
			17,
			EInteraction.PullHingeLeft
		},
		{
			18,
			EInteraction.PushHingeRight
		},
		{
			19,
			EInteraction.PullHingeRight
		},
		{
			20,
			EInteraction.DoorPushForward
		},
		{
			21,
			EInteraction.DoorPullBackward
		},
		{
			22,
			EInteraction.DoorKeyOpen
		},
		{
			23,
			EInteraction.ContainerOpenUp
		},
		{
			24,
			EInteraction.ContainerCloseDown
		},
		{
			25,
			EInteraction.ContainerOpenPull
		},
		{
			26,
			EInteraction.ContainerClosePush
		},
		{
			27,
			EInteraction.ContainerOpenDefault
		},
		{
			28,
			EInteraction.ContainerCloseDefault
		},
		{
			29,
			EInteraction.ContainerHingeUpOpen
		},
		{
			30,
			EInteraction.ContainerHingeUpClose
		},
		{
			31,
			EInteraction.BipodForwardOn
		},
		{
			32,
			EInteraction.BipodForwardOff
		},
		{
			33,
			EInteraction.BipodBackwardOn
		},
		{
			34,
			EInteraction.BipodBackwardOff
		},
		{
			35,
			EInteraction.DoorCardOpen
		},
		{
			36,
			EInteraction.RockGesture
		},
		{
			37,
			EInteraction.PaperGesture
		},
		{
			38,
			EInteraction.ScissorGesture
		},
		{
			39,
			EInteraction.AllRightGesture
		},
		{
			40,
			EInteraction.CompassStart
		},
		{
			41,
			EInteraction.CompassEnd
		}
	};

	// Token: 0x040092A9 RID: 37545
	[NonSerialized]
	public Queue<EInteraction> Queue_0 = new Queue<EInteraction>();

	// Token: 0x040092AA RID: 37546
	[NonSerialized]
	public Queue<EInteraction> Queue_1 = new Queue<EInteraction>();

	// Token: 0x040092AB RID: 37547
	[NonSerialized]
	public List<GClass2729> List_0 = new List<GClass2729>
	{
		new GClass2734(),
		new GClass2735(),
		new GClass2733(),
		new GClass2736(),
		new GClass2732(),
		new GClass2731(),
		new GClass2730()
	};

	// Token: 0x040092AC RID: 37548
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040092AD RID: 37549
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040092AE RID: 37550
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040092AF RID: 37551
	[NonSerialized]
	public EInteraction Einteraction_0;

	// Token: 0x040092B0 RID: 37552
	[NonSerialized]
	public GStruct327? Nullable_0;
}
