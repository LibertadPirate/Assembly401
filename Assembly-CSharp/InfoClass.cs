using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;

// Token: 0x020011AC RID: 4524
public class InfoClass
{
	// Token: 0x170015A1 RID: 5537
	// (get) Token: 0x06008E3D RID: 36413 RVA: 0x001D76F7 File Offset: 0x001D58F7
	// (set) Token: 0x06008E3E RID: 36414 RVA: 0x001D76FF File Offset: 0x001D58FF
	public EPlayerSide Side { get; set; }

	// Token: 0x170015A2 RID: 5538
	// (get) Token: 0x06008E3F RID: 36415 RVA: 0x001D7708 File Offset: 0x001D5908
	// (set) Token: 0x06008E40 RID: 36416 RVA: 0x001D7710 File Offset: 0x001D5910
	public ProfileInfoSettingsClass Settings { get; set; }

	// Token: 0x170015A3 RID: 5539
	// (get) Token: 0x06008E41 RID: 36417 RVA: 0x001D7719 File Offset: 0x001D5919
	// (set) Token: 0x06008E42 RID: 36418 RVA: 0x004A4E00 File Offset: 0x004A3000
	public int Experience
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			if (this.Int_0 == value)
			{
				return;
			}
			int int_ = this.Int_0;
			int level = this.Level;
			this.Int_0 = value;
			int level2 = this.Level;
			Action<int, int> action = this.action_1;
			if (action != null)
			{
				action(this.Int_0, this.Int_0 - int_);
			}
			if (level == level2)
			{
				return;
			}
			Action<int, int> action2 = this.action_2;
			if (action2 == null)
			{
				return;
			}
			action2(level2, level2 - level);
		}
	}

	// Token: 0x1400020D RID: 525
	// (add) Token: 0x06008E43 RID: 36419 RVA: 0x004A4E6C File Offset: 0x004A306C
	// (remove) Token: 0x06008E44 RID: 36420 RVA: 0x004A4EA4 File Offset: 0x004A30A4
	public event Action<EBanType> OnBanChanged
	{
		[CompilerGenerated]
		add
		{
			Action<EBanType> action = this.action_0;
			Action<EBanType> action2;
			do
			{
				action2 = action;
				Action<EBanType> value2 = (Action<EBanType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBanType>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBanType> action = this.action_0;
			Action<EBanType> action2;
			do
			{
				action2 = action;
				Action<EBanType> value2 = (Action<EBanType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBanType>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400020E RID: 526
	// (add) Token: 0x06008E45 RID: 36421 RVA: 0x004A4EDC File Offset: 0x004A30DC
	// (remove) Token: 0x06008E46 RID: 36422 RVA: 0x004A4F14 File Offset: 0x004A3114
	public event Action<int, int> OnExperienceChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.action_1;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.action_1;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400020F RID: 527
	// (add) Token: 0x06008E47 RID: 36423 RVA: 0x004A4F4C File Offset: 0x004A314C
	// (remove) Token: 0x06008E48 RID: 36424 RVA: 0x004A4F84 File Offset: 0x004A3184
	public event Action<int, int> OnLevelChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.action_2;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.action_2;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170015A4 RID: 5540
	// (get) Token: 0x06008E49 RID: 36425 RVA: 0x001D7721 File Offset: 0x001D5921
	public int Level
	{
		get
		{
			return InfoClass.GetLevel(this.Experience);
		}
	}

	// Token: 0x06008E4A RID: 36426 RVA: 0x004A4FBC File Offset: 0x004A31BC
	public InfoClass(ProfileInfoClass descriptor)
	{
		this.Nickname = descriptor.Nickname;
		this.MainProfileNickname = descriptor.MainProfileNickname;
		this.Side = descriptor.Side;
		this.PrestigeLevel = descriptor.PrestigeLevel;
		this.Experience = descriptor.Experience;
		this.RegistrationDate = descriptor.RegistrationDate;
		this.GameVersion = descriptor.GameVersion;
		this.MemberCategory = descriptor.MemberCategory;
		this.SelectedMemberCategory = descriptor.SelectedMemberCategory;
		this.SavageLockTime = descriptor.SavageLockTime;
		this.Settings = descriptor.Settings;
		this.NicknameChangeDate = descriptor.NicknameChangeDate;
		this.IsStreamerModeAvailable = descriptor.IsStreamerModeAvailable;
		this.GroupInviteRestriction = descriptor.GroupInviteRestriction;
		this.HasCoopExtension = descriptor.HasCoopExtension;
		this.HasPveGame = descriptor.HasPveGame;
		this.GroupId = descriptor.GroupId;
		this.TeamId = descriptor.TeamId;
		this.EntryPoint = descriptor.EntryPoint;
		this.Type = descriptor.Type;
		this.LockedMoveCommands = descriptor.LockedMoveCommands;
		foreach (GClass2222 gclass in descriptor.Bans)
		{
			this.AddBan(gclass.Type, gclass.ExpirationTime);
		}
	}

	// Token: 0x06008E4B RID: 36427 RVA: 0x004A5128 File Offset: 0x004A3328
	public static int GetLevel(int experience)
	{
		QuestDictionaryClass<int> table = Singleton<BackendConfigSettingsClass>.Instance.Experience.Level.Table;
		int num = 0;
		for (int i = 0; i < table.Length; i++)
		{
			num += table[i];
			if (experience < num)
			{
				return i;
			}
		}
		return table.Length;
	}

	// Token: 0x06008E4C RID: 36428 RVA: 0x004A5174 File Offset: 0x004A3374
	public static int GetExperience(int level)
	{
		QuestDictionaryClass<int> table = Singleton<BackendConfigSettingsClass>.Instance.Experience.Level.Table;
		int num = 0;
		for (int i = 0; i < table.Length; i++)
		{
			num += table[i];
			if (i == level - 1)
			{
				break;
			}
		}
		return num;
	}

	// Token: 0x06008E4D RID: 36429 RVA: 0x004A51BC File Offset: 0x004A33BC
	public VOIPBanDataClass GetBan(EBanType type)
	{
		this.List_0.RemoveAll(new Predicate<VOIPBanDataClass>(InfoClass.Class1420.class1420_0.method_0));
		foreach (VOIPBanDataClass voipbanDataClass in this.List_0)
		{
			if (voipbanDataClass.Type == type)
			{
				return voipbanDataClass;
			}
		}
		return null;
	}

	// Token: 0x06008E4E RID: 36430 RVA: 0x004A5248 File Offset: 0x004A3448
	public void AddBan(EBanType type, long dateTime)
	{
		this.method_0(type);
		VOIPBanDataClass voipbanDataClass = new VOIPBanDataClass(type, dateTime);
		this.List_0.Add(voipbanDataClass);
		this.method_2(voipbanDataClass);
		Action<EBanType> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(type);
	}

	// Token: 0x06008E4F RID: 36431 RVA: 0x001D772E File Offset: 0x001D592E
	public void RemoveBan(EBanType type)
	{
		if (this.method_0(type))
		{
			Action<EBanType> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(type);
		}
	}

	// Token: 0x06008E50 RID: 36432 RVA: 0x004A528C File Offset: 0x004A348C
	public bool method_0(EBanType type)
	{
		InfoClass.Class1421 @class = new InfoClass.Class1421();
		@class.type = type;
		VOIPBanDataClass voipbanDataClass = this.List_0.FirstOrDefault(new Func<VOIPBanDataClass, bool>(@class.method_0));
		bool flag = voipbanDataClass != null;
		if (flag)
		{
			this.method_1(voipbanDataClass);
		}
		return flag;
	}

	// Token: 0x06008E51 RID: 36433 RVA: 0x001D774A File Offset: 0x001D594A
	public void method_1(VOIPBanDataClass ban)
	{
		this.List_0.Remove(ban);
		ban.Dispose();
	}

	// Token: 0x06008E52 RID: 36434 RVA: 0x004A52CC File Offset: 0x004A34CC
	public void method_2(VOIPBanDataClass ban)
	{
		InfoClass.Class1422 @class = new InfoClass.Class1422();
		@class.InfoClass = this;
		@class.ban = ban;
		@class.ban.OnBanExpired += @class.method_0;
	}

	// Token: 0x06008E53 RID: 36435 RVA: 0x001D775F File Offset: 0x001D595F
	public void method_3(VOIPBanDataClass ban)
	{
		this.method_1(ban);
		Action<EBanType> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(ban.Type);
	}

	// Token: 0x0400763E RID: 30270
	public string Nickname;

	// Token: 0x0400763F RID: 30271
	public double SavageLockTime;

	// Token: 0x04007640 RID: 30272
	public int PrestigeLevel;

	// Token: 0x04007641 RID: 30273
	public string EntryPoint;

	// Token: 0x04007642 RID: 30274
	public long NicknameChangeDate;

	// Token: 0x04007643 RID: 30275
	public bool GroupInviteRestriction;

	// Token: 0x04007644 RID: 30276
	public EMemberCategory SelectedMemberCategory;

	// Token: 0x04007645 RID: 30277
	public readonly string MainProfileNickname;

	// Token: 0x04007646 RID: 30278
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide EplayerSide_0;

	// Token: 0x04007647 RID: 30279
	public readonly int RegistrationDate;

	// Token: 0x04007648 RID: 30280
	public string GroupId;

	// Token: 0x04007649 RID: 30281
	public string TeamId;

	// Token: 0x0400764A RID: 30282
	public readonly string GameVersion;

	// Token: 0x0400764B RID: 30283
	public readonly EProfileType Type;

	// Token: 0x0400764C RID: 30284
	public readonly bool HasCoopExtension;

	// Token: 0x0400764D RID: 30285
	public readonly bool HasPveGame;

	// Token: 0x0400764E RID: 30286
	public readonly bool LockedMoveCommands;

	// Token: 0x0400764F RID: 30287
	public readonly bool IsStreamerModeAvailable;

	// Token: 0x04007650 RID: 30288
	[NonSerialized]
	public List<VOIPBanDataClass> List_0 = new List<VOIPBanDataClass>();

	// Token: 0x04007651 RID: 30289
	[CompilerGenerated]
	[NonSerialized]
	public ProfileInfoSettingsClass ProfileInfoSettingsClass;

	// Token: 0x04007652 RID: 30290
	public readonly EMemberCategory MemberCategory;

	// Token: 0x04007653 RID: 30291
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007654 RID: 30292
	[CompilerGenerated]
	private Action<EBanType> action_0;

	// Token: 0x04007655 RID: 30293
	[CompilerGenerated]
	private Action<int, int> action_1;

	// Token: 0x04007656 RID: 30294
	[CompilerGenerated]
	private Action<int, int> action_2;

	// Token: 0x02002A45 RID: 10821
	[CompilerGenerated]
	[Serializable]
	public class Class1420
	{
		// Token: 0x06012979 RID: 76153 RVA: 0x002424BF File Offset: 0x002406BF
		public bool method_0(VOIPBanDataClass x)
		{
			return x.Expired;
		}

		// Token: 0x0400F071 RID: 61553
		public static readonly InfoClass.Class1420 class1420_0 = new InfoClass.Class1420();

		// Token: 0x0400F072 RID: 61554
		public static Predicate<VOIPBanDataClass> predicate_0;
	}

	// Token: 0x02002A46 RID: 10822
	[CompilerGenerated]
	public class Class1421
	{
		// Token: 0x0601297B RID: 76155 RVA: 0x002424CF File Offset: 0x002406CF
		public bool method_0(VOIPBanDataClass x)
		{
			return x.Type == this.type;
		}

		// Token: 0x0400F073 RID: 61555
		public EBanType type;
	}

	// Token: 0x02002A47 RID: 10823
	[CompilerGenerated]
	public class Class1422
	{
		// Token: 0x0601297D RID: 76157 RVA: 0x002424E7 File Offset: 0x002406E7
		public void method_0()
		{
			this.InfoClass.method_3(this.ban);
		}

		// Token: 0x0400F074 RID: 61556
		public InfoClass InfoClass;

		// Token: 0x0400F075 RID: 61557
		public VOIPBanDataClass ban;
	}
}
