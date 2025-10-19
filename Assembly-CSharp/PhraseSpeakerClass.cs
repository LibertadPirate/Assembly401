using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

// Token: 0x02001207 RID: 4615
public class PhraseSpeakerClass
{
	// Token: 0x14000224 RID: 548
	// (add) Token: 0x060090CA RID: 37066 RVA: 0x004AF64C File Offset: 0x004AD84C
	// (remove) Token: 0x060090CB RID: 37067 RVA: 0x004AF684 File Offset: 0x004AD884
	public event Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> OnPhraseTold
	{
		[CompilerGenerated]
		add
		{
			Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action = this.action_0;
			Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action2;
			do
			{
				action2 = action;
				Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> value2 = (Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action = this.action_0;
			Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action2;
			do
			{
				action2 = action;
				Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> value2 = (Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000225 RID: 549
	// (add) Token: 0x060090CC RID: 37068 RVA: 0x004AF6BC File Offset: 0x004AD8BC
	// (remove) Token: 0x060090CD RID: 37069 RVA: 0x004AF6F4 File Offset: 0x004AD8F4
	public event Action<bool> OnRelease
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001600 RID: 5632
	// (get) Token: 0x060090CE RID: 37070 RVA: 0x001D8F12 File Offset: 0x001D7112
	// (set) Token: 0x060090CF RID: 37071 RVA: 0x001D8F1A File Offset: 0x001D711A
	public int Id { get; set; }

	// Token: 0x17001601 RID: 5633
	// (get) Token: 0x060090D0 RID: 37072 RVA: 0x001D8F23 File Offset: 0x001D7123
	public int Importance
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17001602 RID: 5634
	// (get) Token: 0x060090D1 RID: 37073 RVA: 0x001D8F2B File Offset: 0x001D712B
	public bool Busy
	{
		get
		{
			return Time.time < this.ReleaseTime;
		}
	}

	// Token: 0x17001603 RID: 5635
	// (get) Token: 0x060090D2 RID: 37074 RVA: 0x001D8F3A File Offset: 0x001D713A
	public float TimeLeft
	{
		get
		{
			return this.ReleaseTime - Time.time;
		}
	}

	// Token: 0x17001604 RID: 5636
	// (get) Token: 0x060090D3 RID: 37075 RVA: 0x001D8F48 File Offset: 0x001D7148
	// (set) Token: 0x060090D4 RID: 37076 RVA: 0x001D8F50 File Offset: 0x001D7150
	public string PlayerVoice { get; set; }

	// Token: 0x060090D5 RID: 37077 RVA: 0x001D8F59 File Offset: 0x001D7159
	public void Queue(EPhraseTrigger trigger, ETagStatus tags, float delay, bool demand)
	{
		if (this.OnDemandOnly && (!this.OnDemandOnly || !demand))
		{
			return;
		}
		this.QueuedEvent = trigger;
		this.QueuedTags = tags;
		this.QueuedDelay = Time.time + delay;
	}

	// Token: 0x060090D6 RID: 37078 RVA: 0x001D8F8B File Offset: 0x001D718B
	public void Shut()
	{
		this.QueuedEvent = EPhraseTrigger.PhraseNone;
		this.ReleaseTime = Time.time;
	}

	// Token: 0x060090D7 RID: 37079 RVA: 0x004AF72C File Offset: 0x004AD92C
	[CanBeNull]
	public TagBank Play(EPhraseTrigger trigger, ETagStatus tags, bool demand = false, int? importance = null)
	{
		if (trigger == EPhraseTrigger.None)
		{
			return null;
		}
		string key = ResourceKeyManagerAbstractClass.TakePhrasePath(this.PlayerVoice);
		Voice voice;
		if (!Singleton<IEasyAssets>.Instance.TryGetAsset(out voice, key, null))
		{
			PhraseSpeakerClass.Class396_0.LogError("For some reason " + this.PlayerVoice + " is null", Array.Empty<object>());
			return null;
		}
		TagBank tagBank = null;
		TagBank[] banks = voice.Banks;
		int i = 0;
		while (i < banks.Length)
		{
			TagBank tagBank2 = banks[i];
			if (tagBank2.Trigger == trigger)
			{
				tagBank = tagBank2;
				IL_7C:
				if (tagBank == null)
				{
					PhraseSpeakerClass.Class396_0.LogInfo(string.Concat(new string[]
					{
						"Trigger ",
						trigger.ToStringNoBox<EPhraseTrigger>(),
						" can't be played due ",
						this.PlayerVoice,
						" doesn't have bank for it"
					}), Array.Empty<object>());
					return null;
				}
				if (importance == null)
				{
					importance = new int?(tagBank.Importance);
				}
				if (this.Busy)
				{
					int? num = importance;
					i = this.Int_0;
					if (num.GetValueOrDefault() <= i & num != null)
					{
						PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " skipped due speaker is busy with " + this.Int_0.ToString(), Array.Empty<object>());
						return null;
					}
				}
				if (!Singleton<GameWorld>.Instance.SpeakerManager.FreeToSpeak(trigger, this.Id))
				{
					PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " skipped due speaker is not free to speak", Array.Empty<object>());
					return null;
				}
				tags |= Singleton<GameWorld>.Instance.SpeakerManager.GetGroupStatus(this);
				TaggedClip taggedClip = tagBank.Match((int)tags);
				if (taggedClip == null)
				{
					PhraseSpeakerClass.Class396_0.LogInfo(string.Concat(new string[]
					{
						"Bank ",
						tagBank.name,
						"  has no match for ",
						trigger.ToStringNoBox<EPhraseTrigger>(),
						" with ",
						tags.ToString()
					}), Array.Empty<object>());
					return null;
				}
				if (this.Busy)
				{
					PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " will overwrite current and queued triggers", Array.Empty<object>());
					this.QueuedEvent = EPhraseTrigger.PhraseNone;
				}
				this.Speaking = true;
				this.ReleaseTime = Time.time + taggedClip.Length + 0.1f;
				this.Clip = taggedClip;
				Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action = this.action_0;
				if (action != null)
				{
					action(trigger, taggedClip, tagBank, this);
				}
				if (tagBank.ChainEvent.Who == Chain.ESpeaker.Self && UnityEngine.Random.Range(0, 100) < tagBank.ChainEvent.Probability)
				{
					this.Queue(tagBank.ChainEvent.Event, tags, taggedClip.Length, false);
				}
				this.Int_0 = importance.Value;
				return tagBank;
			}
			else
			{
				i++;
			}
		}
		goto IL_7C;
	}

	// Token: 0x060090D8 RID: 37080 RVA: 0x004AF9E4 File Offset: 0x004ADBE4
	public void PlayDirect(EPhraseTrigger trigger, int index)
	{
		TagBank tagBank;
		if (this.PhrasesBanks.TryGetValue(trigger, out tagBank))
		{
			if (index >= tagBank.Clips.Length)
			{
				Debug.LogErrorFormat("Can't find clip with index:{0}, in phrases bank '{1}'", new object[]
				{
					index,
					trigger
				});
				return;
			}
			TaggedClip taggedClip = tagBank.Clips[index];
			this.Speaking = true;
			this.ReleaseTime = Time.time + taggedClip.Length + 0.1f;
			this.Clip = taggedClip;
			Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(trigger, taggedClip, tagBank, this);
		}
	}

	// Token: 0x060090D9 RID: 37081 RVA: 0x004AFA74 File Offset: 0x004ADC74
	public void PlayExternal(TagBank bank, EPhraseTrigger trigger, ETagStatus tags, int? importance = null)
	{
		if (trigger == EPhraseTrigger.None)
		{
			return;
		}
		if (bank == null)
		{
			PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " can't be played", Array.Empty<object>());
			return;
		}
		if (importance == null)
		{
			importance = new int?(bank.Importance);
		}
		if (this.Busy)
		{
			int? num = importance;
			int int_ = this.Int_0;
			if (num.GetValueOrDefault() <= int_ & num != null)
			{
				PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " skipped due speaker is busy with " + this.Int_0.ToString(), Array.Empty<object>());
				return;
			}
		}
		if (!Singleton<GameWorld>.Instance.SpeakerManager.FreeToSpeak(trigger, this.Id))
		{
			PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " skipped due speaker is not free to speak", Array.Empty<object>());
			return;
		}
		tags |= Singleton<GameWorld>.Instance.SpeakerManager.GetGroupStatus(this);
		TaggedClip taggedClip = bank.Match((int)tags);
		if (taggedClip == null)
		{
			PhraseSpeakerClass.Class396_0.LogInfo(string.Concat(new string[]
			{
				"Bank ",
				bank.name,
				"  has no match for ",
				trigger.ToStringNoBox<EPhraseTrigger>(),
				" with ",
				tags.ToString()
			}), Array.Empty<object>());
			return;
		}
		if (this.Busy)
		{
			PhraseSpeakerClass.Class396_0.LogInfo("Trigger " + trigger.ToStringNoBox<EPhraseTrigger>() + " will overwrite current and queued triggers", Array.Empty<object>());
			this.QueuedEvent = EPhraseTrigger.PhraseNone;
		}
		this.Speaking = true;
		this.ReleaseTime = Time.time + taggedClip.Length + 0.1f;
		this.Clip = taggedClip;
		Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action = this.action_0;
		if (action != null)
		{
			action(trigger, taggedClip, bank, this);
		}
		if (bank.ChainEvent.Who == Chain.ESpeaker.Self && UnityEngine.Random.Range(0, 100) < bank.ChainEvent.Probability)
		{
			this.Queue(bank.ChainEvent.Event, tags, taggedClip.Length, false);
		}
		this.Int_0 = importance.Value;
	}

	// Token: 0x060090DA RID: 37082 RVA: 0x004AFC8C File Offset: 0x004ADE8C
	public virtual void Init(EPlayerSide side, int id, string playerVoice, bool registerInSpeakerManager = true)
	{
		this.SideTag = ((side == EPlayerSide.Bear) ? ETagStatus.Bear : ((side == EPlayerSide.Usec) ? ETagStatus.Usec : ETagStatus.Scav));
		foreach (TagBank tagBank in Singleton<IEasyAssets>.Instance.GetAsset(ResourceKeyManagerAbstractClass.TakePhrasePath(playerVoice), null).Banks)
		{
			if (tagBank != null && !this.PhrasesBanks.ContainsKey(tagBank.Trigger))
			{
				this.PhrasesBanks.Add(tagBank.Trigger, tagBank);
			}
		}
		this.PlayerVoice = playerVoice;
		this.Id = id;
		if (registerInSpeakerManager)
		{
			Singleton<GameWorld>.Instance.SpeakerManager.AddSpeaker(this);
		}
	}

	// Token: 0x060090DB RID: 37083 RVA: 0x004AFD30 File Offset: 0x004ADF30
	public void PlayDirectRandom(EPhraseTrigger trigger)
	{
		TagBank tagBank;
		if (this.PhrasesBanks.TryGetValue(trigger, out tagBank))
		{
			this.PlayDirect(trigger, UnityEngine.Random.Range(0, tagBank.Clips.Length));
		}
	}

	// Token: 0x060090DC RID: 37084 RVA: 0x004AFD64 File Offset: 0x004ADF64
	public void ReplaceVoice(EPlayerSide side, string playerVoice)
	{
		Voice asset = Singleton<IEasyAssets>.Instance.GetAsset(ResourceKeyManagerAbstractClass.TakePhrasePath(playerVoice), null);
		if (asset == null)
		{
			return;
		}
		this.PhrasesBanks.Clear();
		foreach (TagBank tagBank in asset.Banks)
		{
			if (tagBank != null && !this.PhrasesBanks.ContainsKey(tagBank.Trigger))
			{
				this.PhrasesBanks.Add(tagBank.Trigger, tagBank);
			}
		}
	}

	// Token: 0x060090DD RID: 37085 RVA: 0x004AFDE0 File Offset: 0x004ADFE0
	public void ManualUpdate(float dt)
	{
		if (this.Busy)
		{
			return;
		}
		if (this.QueuedEvent != EPhraseTrigger.PhraseNone)
		{
			if (this.QueuedDelay < Time.time)
			{
				this.Play(this.QueuedEvent, this.QueuedTags, true, null);
				this.QueuedEvent = EPhraseTrigger.PhraseNone;
			}
			return;
		}
		if (this.Speaking)
		{
			this.Speaking = false;
			Action<bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(false);
		}
	}

	// Token: 0x060090DE RID: 37086 RVA: 0x001D8F9F File Offset: 0x001D719F
	public void OnDestroy()
	{
		Action<bool> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(true);
	}

	// Token: 0x04007956 RID: 31062
	[NonSerialized]
	public const float Float_0 = 0.1f;

	// Token: 0x04007957 RID: 31063
	[NonSerialized]
	public static PhraseSpeakerClass.Class396 Class396_0 = new PhraseSpeakerClass.Class396(LoggerMode.Add);

	// Token: 0x04007958 RID: 31064
	public readonly Dictionary<EPhraseTrigger, TagBank> PhrasesBanks = GClass866<EPhraseTrigger>.GetDictWith<TagBank>();

	// Token: 0x04007959 RID: 31065
	public bool OnDemandOnly;

	// Token: 0x0400795A RID: 31066
	public float ReleaseTime;

	// Token: 0x0400795B RID: 31067
	public bool Speaking;

	// Token: 0x0400795C RID: 31068
	public EPhraseTrigger QueuedEvent = EPhraseTrigger.PhraseNone;

	// Token: 0x0400795D RID: 31069
	public ETagStatus QueuedTags;

	// Token: 0x0400795E RID: 31070
	public ETagStatus SideTag;

	// Token: 0x0400795F RID: 31071
	public float QueuedDelay;

	// Token: 0x04007960 RID: 31072
	[CompilerGenerated]
	private Action<EPhraseTrigger, TaggedClip, TagBank, PhraseSpeakerClass> action_0;

	// Token: 0x04007961 RID: 31073
	[CompilerGenerated]
	private Action<bool> action_1;

	// Token: 0x04007962 RID: 31074
	public TaggedClip Clip;

	// Token: 0x04007963 RID: 31075
	public BifacialTransform TrackTransform;

	// Token: 0x04007964 RID: 31076
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007965 RID: 31077
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x04007966 RID: 31078
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x02002A8D RID: 10893
	public class Class396 : LoggerClass
	{
		// Token: 0x06012A5C RID: 76380 RVA: 0x00242EC1 File Offset: 0x002410C1
		public Class396(LoggerMode mode) : base(LogManager.GetLogger("speaker"), mode, false)
		{
		}
	}
}
