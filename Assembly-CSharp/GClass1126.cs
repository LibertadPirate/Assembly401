using System;
using System.Runtime.CompilerServices;
using Audio.AuxiliaryAudioUtils;
using UnityEngine;

// Token: 0x02000A87 RID: 2695
public class GClass1126 : IDisposable
{
	// Token: 0x17000C70 RID: 3184
	// (get) Token: 0x06005691 RID: 22161 RVA: 0x001B2040 File Offset: 0x001B0240
	public bool IsValid
	{
		get
		{
			return this.SourceContainerClass.IsValid;
		}
	}

	// Token: 0x17000C71 RID: 3185
	// (get) Token: 0x06005692 RID: 22162 RVA: 0x001B204D File Offset: 0x001B024D
	// (set) Token: 0x06005693 RID: 22163 RVA: 0x001B2055 File Offset: 0x001B0255
	public EAudioSourcePriority Priority { get; set; }

	// Token: 0x17000C72 RID: 3186
	// (get) Token: 0x06005694 RID: 22164 RVA: 0x001B205E File Offset: 0x001B025E
	// (set) Token: 0x06005695 RID: 22165 RVA: 0x001B2066 File Offset: 0x001B0266
	public int FramesToSkip { get; set; }

	// Token: 0x17000C73 RID: 3187
	// (get) Token: 0x06005696 RID: 22166 RVA: 0x001B206F File Offset: 0x001B026F
	// (set) Token: 0x06005697 RID: 22167 RVA: 0x001B2077 File Offset: 0x001B0277
	public int SkippedFrames { get; set; }

	// Token: 0x06005698 RID: 22168 RVA: 0x003E0100 File Offset: 0x003DE300
	public GClass1126(GClass1180 priorityCalculator, SourceContainerClass sourceContainer, Transform listenerTransform, LoggerClass logger)
	{
		this.Gclass1180_0 = priorityCalculator;
		this.Gclass1141_0 = GClass1141.Create(listenerTransform, sourceContainer.OcclusionTest, logger);
		this.Gclass1141_0.SetAudioSourceContainer(sourceContainer);
		this.SourceContainerClass = sourceContainer;
		this.Transform_0 = listenerTransform;
		this.UpdatePriority();
		this.method_5();
		this.method_0();
	}

	// Token: 0x06005699 RID: 22169 RVA: 0x003E015C File Offset: 0x003DE35C
	public void method_0()
	{
		this.SourceContainerClass.OnSourceAdded += this.method_1;
		this.SourceContainerClass.OnSourcePlayed += this.method_2;
		this.SourceContainerClass.OnSourceRemoved += this.UpdatePriority;
		if (!this.SourceContainerClass.IsLongTermSupported)
		{
			this.SourceContainerClass.OnContainerEmpty += this.method_3;
		}
	}

	// Token: 0x0600569A RID: 22170 RVA: 0x001B2080 File Offset: 0x001B0280
	public void ManualUpdate()
	{
		if (!this.IsValid)
		{
			return;
		}
		this.UpdatePriority();
		if (this.Priority == EAudioSourcePriority.OutOfRange)
		{
			return;
		}
		this.Gclass1141_0.ManualUpdate();
	}

	// Token: 0x0600569B RID: 22171 RVA: 0x001B20A5 File Offset: 0x001B02A5
	public void ManualLateUpdate()
	{
		if (this.Priority == EAudioSourcePriority.OutOfRange)
		{
			return;
		}
		this.Gclass1141_0.ManualLateUpdate();
	}

	// Token: 0x0600569C RID: 22172 RVA: 0x001B20BB File Offset: 0x001B02BB
	public void ForceUpdate()
	{
		this.UpdatePriority();
		if (this.Priority == EAudioSourcePriority.OutOfRange)
		{
			return;
		}
		this.Gclass1141_0.ForceUpdate();
	}

	// Token: 0x0600569D RID: 22173 RVA: 0x001B20D7 File Offset: 0x001B02D7
	public void method_1(BetterSource source)
	{
		this.UpdatePriority();
		this.UpdateOcclusionEffects(true);
	}

	// Token: 0x0600569E RID: 22174 RVA: 0x001B20E6 File Offset: 0x001B02E6
	public void method_2()
	{
		this.UpdateOcclusionEffects(true);
	}

	// Token: 0x0600569F RID: 22175 RVA: 0x001B20EF File Offset: 0x001B02EF
	public void UpdateOcclusionEffects(bool updateImmediately = false)
	{
		this.Gclass1141_0.UpdateOcclusionEffects(this.SourceContainerClass, updateImmediately);
	}

	// Token: 0x060056A0 RID: 22176 RVA: 0x003E01D4 File Offset: 0x003DE3D4
	public void UpdatePriority()
	{
		EAudioSourcePriority eaudioSourcePriority;
		if (!this.SourceContainerClass.IsValid)
		{
			eaudioSourcePriority = EAudioSourcePriority.OutOfRange;
		}
		else
		{
			float sqrMagnitude = (this.Transform_0.position - this.SourceContainerClass.CurrentPosition).sqrMagnitude;
			eaudioSourcePriority = this.Gclass1180_0.GetPriority(sqrMagnitude, this.SourceContainerClass.SqrMaxDistance + 25f);
		}
		if (eaudioSourcePriority != this.Priority)
		{
			this.Priority = eaudioSourcePriority;
			this.method_5();
		}
	}

	// Token: 0x060056A1 RID: 22177 RVA: 0x001B2103 File Offset: 0x001B0303
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Priority = EAudioSourcePriority.OutOfRange;
		this.method_4();
		GClass1141 gclass1141_ = this.Gclass1141_0;
		if (gclass1141_ != null)
		{
			gclass1141_.Dispose();
		}
		this.Bool_0 = true;
	}

	// Token: 0x060056A2 RID: 22178 RVA: 0x001B2133 File Offset: 0x001B0333
	public void method_3(int containerID)
	{
		GClass1141 gclass1141_ = this.Gclass1141_0;
		if (gclass1141_ != null)
		{
			gclass1141_.Dispose();
		}
		this.Priority = EAudioSourcePriority.OutOfRange;
		this.method_5();
	}

	// Token: 0x060056A3 RID: 22179 RVA: 0x003E024C File Offset: 0x003DE44C
	public void method_4()
	{
		if (this.SourceContainerClass != null)
		{
			this.SourceContainerClass.OnSourceAdded -= this.method_1;
			this.SourceContainerClass.OnSourcePlayed -= this.method_2;
			this.SourceContainerClass.OnContainerEmpty -= this.method_3;
			this.SourceContainerClass.OnSourceRemoved -= this.UpdatePriority;
		}
	}

	// Token: 0x060056A4 RID: 22180 RVA: 0x003E02C0 File Offset: 0x003DE4C0
	public void method_5()
	{
		switch (this.Priority)
		{
		case EAudioSourcePriority.Low:
			this.FramesToSkip = 2;
			break;
		case EAudioSourcePriority.Medium:
			this.FramesToSkip = 1;
			break;
		case EAudioSourcePriority.High:
			this.FramesToSkip = 0;
			break;
		default:
			this.FramesToSkip = int.MaxValue;
			break;
		}
		this.SkippedFrames = 0;
	}

	// Token: 0x060056A5 RID: 22181 RVA: 0x003E0318 File Offset: 0x003DE518
	public ~GClass1126()
	{
		this.Dispose();
	}

	// Token: 0x04004C2C RID: 19500
	[NonSerialized]
	public const float Float_0 = 25f;

	// Token: 0x04004C2D RID: 19501
	[NonSerialized]
	public GClass1141 Gclass1141_0;

	// Token: 0x04004C2E RID: 19502
	[NonSerialized]
	public SourceContainerClass SourceContainerClass;

	// Token: 0x04004C2F RID: 19503
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004C30 RID: 19504
	[NonSerialized]
	public GClass1180 Gclass1180_0;

	// Token: 0x04004C31 RID: 19505
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004C32 RID: 19506
	[CompilerGenerated]
	[NonSerialized]
	public EAudioSourcePriority EaudioSourcePriority_0;

	// Token: 0x04004C33 RID: 19507
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004C34 RID: 19508
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;
}
