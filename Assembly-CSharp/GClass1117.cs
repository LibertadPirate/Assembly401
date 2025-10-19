using System;
using Audio.Data;
using EFT.DataProviding;
using UnityEngine;

// Token: 0x02000A6E RID: 2670
public class GClass1117 : GClass1116
{
	// Token: 0x060055DD RID: 21981 RVA: 0x003DDB10 File Offset: 0x003DBD10
	public GClass1117(BtrDriverSoundBankContainer soundContainer, Transform speakerTransform)
	{
		GClass3670.CreateData<GClass1175>(EDataLifeTime.Raid);
		this.Gclass1175_0 = GClass3670.GetData<GClass1175>();
		this.Gclass1175_0.SetPhrasesData(soundContainer);
		BetterSource source = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.VehicleInSpeech, true, true);
		this.Ginterface81_0 = new GClass1114(speakerTransform, source);
		this.Ginterface82_0 = new GClass1115(this.Ginterface81_0);
		this.Ginterface82_0.EventReceived += this.method_1;
	}

	// Token: 0x060055DE RID: 21982 RVA: 0x003DDB88 File Offset: 0x003DBD88
	public override void OnUpdate(float dt)
	{
		base.OnUpdate(dt);
		this.Ginterface81_0.ManualUpdate(dt);
		if (!this.Ginterface81_0.IsPlaying && Time.realtimeSinceStartup >= this.Float_2)
		{
			SoundBankWithSettings bank;
			if (this.Gclass1175_0.TryGetBank(EBtrDriverPhraseTrigger.Mutter, out bank))
			{
				this.Ginterface81_0.Play(bank, false);
				this.method_2();
			}
			return;
		}
	}

	// Token: 0x060055DF RID: 21983 RVA: 0x001B1762 File Offset: 0x001AF962
	public float method_0()
	{
		return Time.realtimeSinceStartup + UnityEngine.Random.Range(25f, 30f);
	}

	// Token: 0x060055E0 RID: 21984 RVA: 0x001B1779 File Offset: 0x001AF979
	public void method_1()
	{
		this.method_2();
	}

	// Token: 0x060055E1 RID: 21985 RVA: 0x001B1781 File Offset: 0x001AF981
	public void method_2()
	{
		this.Float_2 = this.method_0();
	}

	// Token: 0x060055E2 RID: 21986 RVA: 0x001B178F File Offset: 0x001AF98F
	public override void Dispose()
	{
		this.Ginterface81_0.Dispose();
		this.Ginterface82_0.EventReceived -= this.method_1;
		this.Ginterface82_0.Dispose();
		base.Dispose();
	}

	// Token: 0x04004BA0 RID: 19360
	[NonSerialized]
	public const float Float_0 = 25f;

	// Token: 0x04004BA1 RID: 19361
	[NonSerialized]
	public const float Float_1 = 30f;

	// Token: 0x04004BA2 RID: 19362
	[NonSerialized]
	public GInterface81 Ginterface81_0;

	// Token: 0x04004BA3 RID: 19363
	[NonSerialized]
	public GInterface82 Ginterface82_0;

	// Token: 0x04004BA4 RID: 19364
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004BA5 RID: 19365
	[NonSerialized]
	public GClass1175 Gclass1175_0;
}
