using System;
using System.Runtime.CompilerServices;
using Audio.Data;

// Token: 0x02000A6A RID: 2666
public class GClass1113 : GInterface81, IDisposable
{
	// Token: 0x17000C66 RID: 3174
	// (get) Token: 0x060055C2 RID: 21954 RVA: 0x001B169A File Offset: 0x001AF89A
	// (set) Token: 0x060055C3 RID: 21955 RVA: 0x001B16A2 File Offset: 0x001AF8A2
	public virtual bool IsPlaying { get; set; }

	// Token: 0x060055C4 RID: 21956 RVA: 0x001B16AB File Offset: 0x001AF8AB
	public void Play(SoundBankWithSettings bank, bool stereo = false)
	{
		this.OnPlay(bank, stereo);
		this.IsPlaying = true;
	}

	// Token: 0x060055C5 RID: 21957 RVA: 0x001B16BC File Offset: 0x001AF8BC
	public void ManualUpdate(float dt = 0f)
	{
		this.OnUpdate(dt);
	}

	// Token: 0x060055C6 RID: 21958 RVA: 0x001B16C5 File Offset: 0x001AF8C5
	public void Stop()
	{
		this.OnStop();
		this.IsPlaying = false;
	}

	// Token: 0x060055C7 RID: 21959 RVA: 0x001B16D4 File Offset: 0x001AF8D4
	public virtual void OnPlay(SoundBankWithSettings bank, bool stereo = false)
	{
	}

	// Token: 0x060055C8 RID: 21960 RVA: 0x001B16D6 File Offset: 0x001AF8D6
	public virtual void OnUpdate(float dt)
	{
	}

	// Token: 0x060055C9 RID: 21961 RVA: 0x001B16D8 File Offset: 0x001AF8D8
	public virtual void OnStop()
	{
	}

	// Token: 0x060055CA RID: 21962 RVA: 0x001B16DA File Offset: 0x001AF8DA
	public virtual void Dispose()
	{
	}

	// Token: 0x04004B9A RID: 19354
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
