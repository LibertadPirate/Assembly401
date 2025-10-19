using System;
using UnityEngine.Audio;

// Token: 0x0200152C RID: 5420
public class GClass2587 : IDisposable
{
	// Token: 0x0600AC72 RID: 44146 RVA: 0x001EA8F7 File Offset: 0x001E8AF7
	public GClass2587(HeadphonesTemplateClass defaultTemplate, GInterface272 headphonesFactory, AudioMixer masterMixer, GInterface91 mixerFader, GClass1096.GClass1107 headphonesSettings)
	{
		this.Ginterface91_0 = mixerFader;
		this.Ginterface271_0 = headphonesFactory.CreateHeadphones(masterMixer, mixerFader, headphonesSettings);
		this.HeadphonesTemplateClass = defaultTemplate;
		this.HeadphonesTemplateClass_1 = defaultTemplate;
	}

	// Token: 0x17001A34 RID: 6708
	// (get) Token: 0x0600AC73 RID: 44147 RVA: 0x001EA926 File Offset: 0x001E8B26
	public HeadphonesTemplateClass CurrentTemplate
	{
		get
		{
			return this.HeadphonesTemplateClass_1 ?? this.HeadphonesTemplateClass;
		}
	}

	// Token: 0x0600AC74 RID: 44148 RVA: 0x001EA938 File Offset: 0x001E8B38
	public void ApplyTemplate(HeadphonesTemplateClass template)
	{
		this.Ginterface91_0.StopFade();
		this.HeadphonesTemplateClass_1 = template;
		this.Ginterface271_0.Configure(template);
		GlobalEventHandlerClass.CreateEvent<GClass3554>().Invoke(template);
	}

	// Token: 0x0600AC75 RID: 44149 RVA: 0x001EA963 File Offset: 0x001E8B63
	public void EnabledHeadphones(bool enabled)
	{
		this.ApplyTemplate(enabled ? this.HeadphonesTemplateClass_1 : this.HeadphonesTemplateClass);
	}

	// Token: 0x0600AC76 RID: 44150 RVA: 0x001EA97C File Offset: 0x001E8B7C
	public void Dispose()
	{
		GInterface91 ginterface91_ = this.Ginterface91_0;
		if (ginterface91_ != null)
		{
			ginterface91_.StopFade();
		}
		GInterface91 ginterface91_2 = this.Ginterface91_0;
		if (ginterface91_2 == null)
		{
			return;
		}
		ginterface91_2.Dispose();
	}

	// Token: 0x04008A8E RID: 35470
	[NonSerialized]
	public GInterface91 Ginterface91_0;

	// Token: 0x04008A8F RID: 35471
	[NonSerialized]
	public GInterface271 Ginterface271_0;

	// Token: 0x04008A90 RID: 35472
	[NonSerialized]
	public HeadphonesTemplateClass HeadphonesTemplateClass;

	// Token: 0x04008A91 RID: 35473
	[NonSerialized]
	public HeadphonesTemplateClass HeadphonesTemplateClass_1;
}
