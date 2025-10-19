using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Hideout;

// Token: 0x02001410 RID: 5136
public class GClass2448
{
	// Token: 0x1400027D RID: 637
	// (add) Token: 0x0600A500 RID: 42240 RVA: 0x004EFEE8 File Offset: 0x004EE0E8
	// (remove) Token: 0x0600A501 RID: 42241 RVA: 0x004EFF20 File Offset: 0x004EE120
	public event Action<GClass2448, GStruct297> OnChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2448, GStruct297> action = this.action_0;
			Action<GClass2448, GStruct297> action2;
			do
			{
				action2 = action;
				Action<GClass2448, GStruct297> value2 = (Action<GClass2448, GStruct297>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2448, GStruct297>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2448, GStruct297> action = this.action_0;
			Action<GClass2448, GStruct297> action2;
			do
			{
				action2 = action;
				Action<GClass2448, GStruct297> value2 = (Action<GClass2448, GStruct297>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2448, GStruct297>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170018A6 RID: 6310
	// (get) Token: 0x0600A502 RID: 42242 RVA: 0x001E592B File Offset: 0x001E3B2B
	// (set) Token: 0x0600A503 RID: 42243 RVA: 0x004EFF58 File Offset: 0x004EE158
	public EDetailsType Type
	{
		get
		{
			return this.Gstruct297_0.Type;
		}
		set
		{
			if (this.Gstruct297_0.Type == value)
			{
				return;
			}
			GStruct297 gstruct297_ = this.Gstruct297_0;
			this.Gstruct297_0.Type = value;
			Action<GClass2448, GStruct297> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, gstruct297_);
		}
	}

	// Token: 0x170018A7 RID: 6311
	// (get) Token: 0x0600A504 RID: 42244 RVA: 0x001E5938 File Offset: 0x001E3B38
	// (set) Token: 0x0600A505 RID: 42245 RVA: 0x004EFF9C File Offset: 0x004EE19C
	public bool IsActive
	{
		get
		{
			return this.Gstruct297_0.IsActive;
		}
		set
		{
			if (this.Gstruct297_0.IsActive == value)
			{
				return;
			}
			GStruct297 gstruct297_ = this.Gstruct297_0;
			this.Gstruct297_0.IsActive = value;
			Action<GClass2448, GStruct297> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, gstruct297_);
		}
	}

	// Token: 0x170018A8 RID: 6312
	// (get) Token: 0x0600A506 RID: 42246 RVA: 0x001E5945 File Offset: 0x001E3B45
	// (set) Token: 0x0600A507 RID: 42247 RVA: 0x004EFFE0 File Offset: 0x004EE1E0
	public int Percentages
	{
		get
		{
			return this.Gstruct297_0.Percentages;
		}
		set
		{
			if (this.Gstruct297_0.Percentages == value)
			{
				return;
			}
			GStruct297 gstruct297_ = this.Gstruct297_0;
			this.Gstruct297_0.Percentages = value;
			Action<GClass2448, GStruct297> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, gstruct297_);
		}
	}

	// Token: 0x170018A9 RID: 6313
	// (get) Token: 0x0600A508 RID: 42248 RVA: 0x001E5952 File Offset: 0x001E3B52
	// (set) Token: 0x0600A509 RID: 42249 RVA: 0x004F0024 File Offset: 0x004EE224
	public int Time
	{
		get
		{
			return this.Gstruct297_0.Value;
		}
		set
		{
			if (this.Gstruct297_0.Value == value)
			{
				return;
			}
			GStruct297 gstruct297_ = this.Gstruct297_0;
			this.Gstruct297_0.Value = value;
			Action<GClass2448, GStruct297> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this, gstruct297_);
		}
	}

	// Token: 0x170018AA RID: 6314
	// (get) Token: 0x0600A50A RID: 42250 RVA: 0x004F0068 File Offset: 0x004EE268
	public string Text
	{
		get
		{
			if (!this.IsActive)
			{
				return string.Empty;
			}
			EDetailsType type = this.Type;
			switch (type)
			{
			case EDetailsType.Fuel:
				return string.Format("{0} {1}% ({2})...", "hideout/Fuel".Localized(null), this.Percentages, this.Time.ToTimeString());
			case EDetailsType.NoFuel:
				return "hideout/No fuel!".Localized(null);
			case EDetailsType.SwitchedOff:
				return "hideout/Switched off".Localized(null);
			case EDetailsType.Producing:
			case EDetailsType.Charging:
				break;
			case EDetailsType.ItemsReady:
				return "hideout/Items ready".Localized(null);
			default:
				if (type == EDetailsType.Bestowed)
				{
					return "hideout/Bestowed".Localized(null);
				}
				break;
			}
			string str = (this.Time > 0) ? (" (" + this.Time.ToTimeString() + ")") : "";
			return ("hideout/" + this.Type.ToString()).Localized(null) + str + "...";
		}
	}

	// Token: 0x0600A50B RID: 42251 RVA: 0x001E595F File Offset: 0x001E3B5F
	public GClass2448 Copy()
	{
		return new GClass2448
		{
			Type = this.Type,
			IsActive = this.IsActive,
			Percentages = this.Percentages,
			Time = this.Time
		};
	}

	// Token: 0x04008589 RID: 34185
	[NonSerialized]
	public const string String_0 = "hideout/Fuel";

	// Token: 0x0400858A RID: 34186
	[NonSerialized]
	public const string String_1 = "hideout/No fuel!";

	// Token: 0x0400858B RID: 34187
	[NonSerialized]
	public const string String_2 = "hideout/Switched off";

	// Token: 0x0400858C RID: 34188
	[NonSerialized]
	public const string String_3 = "hideout/Items ready";

	// Token: 0x0400858D RID: 34189
	[NonSerialized]
	public const string String_4 = "hideout/Bestowed";

	// Token: 0x0400858E RID: 34190
	[CompilerGenerated]
	private Action<GClass2448, GStruct297> action_0;

	// Token: 0x0400858F RID: 34191
	[NonSerialized]
	public GStruct297 Gstruct297_0;
}
