using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.ConfiguredAudioPlayer;
using Comfort.Common;
using EFT.UI;
using UnityEngine.Audio;

// Token: 0x020009F2 RID: 2546
public class GClass1046 : GInterface61
{
	// Token: 0x060052F4 RID: 21236 RVA: 0x003D6D3C File Offset: 0x003D4F3C
	public GClass1046(GClass3669 animationController, GClass3619 dialogController, AudioClipDataConfigurator clipData)
	{
		this.Gclass3669_0 = animationController;
		this.Gclass3619_0 = dialogController;
		this.AudioClipDataConfigurator_0 = clipData;
		BetterAudio betterAudio;
		if (MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
		{
			AudioMixerGroup masterMixerGroup = betterAudio.MasterMixerGroup;
			this.Ginterface90_0 = new GClass1176(betterAudio, BetterAudio.AudioSourceGroupType.Nonspatial, masterMixerGroup);
			this.Ginterface90_1 = new GClass1176(betterAudio, BetterAudio.AudioSourceGroupType.Nonspatial, masterMixerGroup);
			this.Ginterface90_2 = new GClass1177(betterAudio, BetterAudio.AudioSourceGroupType.Nonspatial, masterMixerGroup);
			this.Ginterface90_3 = new GClass1177(betterAudio, BetterAudio.AudioSourceGroupType.Nonspatial, masterMixerGroup);
			this.List_0.Clear();
			this.List_0.Add(this.Ginterface90_0);
			this.List_0.Add(this.Ginterface90_1);
			this.List_0.Add(this.Ginterface90_2);
			this.List_0.Add(this.Ginterface90_3);
			return;
		}
		GClass722.Instance.LogError(string.Format("Can't initialize {0}", typeof(GClass1046)), Array.Empty<object>());
	}

	// Token: 0x060052F5 RID: 21237 RVA: 0x003D6E34 File Offset: 0x003D5034
	public void Initialize()
	{
		CompositeDisposableClass compositeDisposableClass = this.CompositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		this.CompositeDisposableClass = new CompositeDisposableClass(6);
		GUISounds instance = Singleton<GUISounds>.Instance;
		if (instance == null)
		{
			GClass722.Instance.LogError("GUISounds not found in Execute", Array.Empty<object>());
		}
		else
		{
			this.Gclass3669_0.OnMusicChanged += this.method_0;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_7));
			this.Gclass3669_0.OnSoundChanged += this.method_1;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_8));
			this.Gclass3669_0.OnStartTypeWriter += this.method_2;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_9));
			this.Gclass3669_0.OnCompleteTypeWriter += this.method_3;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_10));
			this.Gclass3669_0.OnSkipTypeWriter += this.method_3;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_11));
			this.Gclass3619_0.OnActionFinished += this.method_4;
			this.CompositeDisposableClass.AddDisposable(new Action(this.method_12));
			instance.SetHideoutLowPassFilter(false, 2f, true);
		}
		this.method_5("targrad_start_game");
	}

	// Token: 0x060052F6 RID: 21238 RVA: 0x001AF571 File Offset: 0x001AD771
	public void method_0(string musicName)
	{
		this.method_6(this.Ginterface90_0, musicName);
	}

	// Token: 0x060052F7 RID: 21239 RVA: 0x001AF580 File Offset: 0x001AD780
	public void method_1(string musicName)
	{
		this.method_6(this.Ginterface90_1, musicName);
	}

	// Token: 0x060052F8 RID: 21240 RVA: 0x001AF58F File Offset: 0x001AD78F
	public void method_2(string text)
	{
		this.method_6(this.Ginterface90_2, "targrad_quill");
	}

	// Token: 0x060052F9 RID: 21241 RVA: 0x001AF5A2 File Offset: 0x001AD7A2
	public void method_3()
	{
		this.Ginterface90_2.Stop(false, null);
	}

	// Token: 0x060052FA RID: 21242 RVA: 0x001AF5B1 File Offset: 0x001AD7B1
	public void method_4(GClass3629 action)
	{
		if (action.Type == GClass3629.EActionType.QuitAction)
		{
			this.method_5("targrad_quit_game");
		}
	}

	// Token: 0x060052FB RID: 21243 RVA: 0x001AF5C7 File Offset: 0x001AD7C7
	public void method_5(string soundName)
	{
		this.method_6(this.Ginterface90_3, soundName);
	}

	// Token: 0x060052FC RID: 21244 RVA: 0x003D6FB4 File Offset: 0x003D51B4
	public void Release(bool allowFadeOut = false, Action onCompleted = null)
	{
		GClass1046.Class742 @class = new GClass1046.Class742();
		@class.onCompleted = onCompleted;
		CompositeDisposableClass compositeDisposableClass = this.CompositeDisposableClass;
		if (compositeDisposableClass != null)
		{
			compositeDisposableClass.Dispose();
		}
		@class.remaining = this.List_0.Count;
		if (@class.remaining != 0)
		{
			foreach (GInterface90 ginterface in this.List_0)
			{
				ginterface.Release(allowFadeOut, new Action(@class.method_0));
			}
			GUISounds instance = Singleton<GUISounds>.Instance;
			if (instance != null)
			{
				instance.SetHideoutLowPassFilter(true, 2f, false);
			}
			return;
		}
		Action onCompleted2 = @class.onCompleted;
		if (onCompleted2 == null)
		{
			return;
		}
		onCompleted2();
	}

	// Token: 0x060052FD RID: 21245 RVA: 0x003D7078 File Offset: 0x003D5278
	public void method_6(GInterface90 player, string soundName)
	{
		AudioClipConfig config;
		if (this.AudioClipDataConfigurator_0.TryGetValue(soundName, out config))
		{
			player.Play(config);
			return;
		}
		GClass722.Instance.LogError("can't find audio config for: " + soundName, Array.Empty<object>());
	}

	// Token: 0x060052FE RID: 21246 RVA: 0x001AF5D6 File Offset: 0x001AD7D6
	[CompilerGenerated]
	public void method_7()
	{
		this.Gclass3669_0.OnMusicChanged -= this.method_0;
	}

	// Token: 0x060052FF RID: 21247 RVA: 0x001AF5EF File Offset: 0x001AD7EF
	[CompilerGenerated]
	public void method_8()
	{
		this.Gclass3669_0.OnSoundChanged -= this.method_1;
	}

	// Token: 0x06005300 RID: 21248 RVA: 0x001AF608 File Offset: 0x001AD808
	[CompilerGenerated]
	public void method_9()
	{
		this.Gclass3669_0.OnStartTypeWriter -= this.method_2;
	}

	// Token: 0x06005301 RID: 21249 RVA: 0x001AF621 File Offset: 0x001AD821
	[CompilerGenerated]
	public void method_10()
	{
		this.Gclass3669_0.OnCompleteTypeWriter -= this.method_3;
	}

	// Token: 0x06005302 RID: 21250 RVA: 0x001AF63A File Offset: 0x001AD83A
	[CompilerGenerated]
	public void method_11()
	{
		this.Gclass3669_0.OnSkipTypeWriter -= this.method_3;
	}

	// Token: 0x06005303 RID: 21251 RVA: 0x001AF653 File Offset: 0x001AD853
	[CompilerGenerated]
	public void method_12()
	{
		this.Gclass3619_0.OnActionFinished -= this.method_4;
	}

	// Token: 0x0400498B RID: 18827
	[NonSerialized]
	public const string String_0 = "targrad_quill";

	// Token: 0x0400498C RID: 18828
	[NonSerialized]
	public const string String_1 = "targrad_quit_game";

	// Token: 0x0400498D RID: 18829
	[NonSerialized]
	public const string String_2 = "targrad_start_game";

	// Token: 0x0400498E RID: 18830
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x0400498F RID: 18831
	[NonSerialized]
	public GClass3669 Gclass3669_0;

	// Token: 0x04004990 RID: 18832
	[NonSerialized]
	public GClass3619 Gclass3619_0;

	// Token: 0x04004991 RID: 18833
	[NonSerialized]
	public AudioClipDataConfigurator AudioClipDataConfigurator_0;

	// Token: 0x04004992 RID: 18834
	[NonSerialized]
	public GInterface90 Ginterface90_0;

	// Token: 0x04004993 RID: 18835
	[NonSerialized]
	public GInterface90 Ginterface90_1;

	// Token: 0x04004994 RID: 18836
	[NonSerialized]
	public GInterface90 Ginterface90_2;

	// Token: 0x04004995 RID: 18837
	[NonSerialized]
	public GInterface90 Ginterface90_3;

	// Token: 0x04004996 RID: 18838
	[NonSerialized]
	public List<GInterface90> List_0 = new List<GInterface90>();

	// Token: 0x04004997 RID: 18839
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass;

	// Token: 0x0200264B RID: 9803
	[CompilerGenerated]
	public class Class742
	{
		// Token: 0x0601191E RID: 71966 RVA: 0x00668AB4 File Offset: 0x00666CB4
		public void method_0()
		{
			int num = this.remaining - 1;
			this.remaining = num;
			if (num == 0)
			{
				Action action = this.onCompleted;
				if (action == null)
				{
					return;
				}
				action();
			}
		}

		// Token: 0x0400E01D RID: 57373
		public int remaining;

		// Token: 0x0400E01E RID: 57374
		public Action onCompleted;
	}
}
