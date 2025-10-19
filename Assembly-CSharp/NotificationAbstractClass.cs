using System;
using System.Runtime.CompilerServices;
using EFT.Communications;
using EFT.UI;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020014B2 RID: 5298
public abstract class NotificationAbstractClass
{
	// Token: 0x1700196A RID: 6506
	// (get) Token: 0x0600A9F2 RID: 43506
	public abstract string Description { get; }

	// Token: 0x1700196B RID: 6507
	// (get) Token: 0x0600A9F3 RID: 43507 RVA: 0x001E921D File Offset: 0x001E741D
	public virtual ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Default;
		}
	}

	// Token: 0x1700196C RID: 6508
	// (get) Token: 0x0600A9F4 RID: 43508 RVA: 0x001E9220 File Offset: 0x001E7420
	public virtual bool ShowNotification
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700196D RID: 6509
	// (get) Token: 0x0600A9F5 RID: 43509 RVA: 0x004FCB44 File Offset: 0x004FAD44
	public virtual Color? TextColor
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700196E RID: 6510
	// (get) Token: 0x0600A9F6 RID: 43510 RVA: 0x004FCB5C File Offset: 0x004FAD5C
	public virtual Color? BackgroundColor
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700196F RID: 6511
	// (get) Token: 0x0600A9F7 RID: 43511 RVA: 0x001E9223 File Offset: 0x001E7423
	// (set) Token: 0x0600A9F8 RID: 43512 RVA: 0x001E922B File Offset: 0x001E742B
	public virtual bool ShowImmediately { get; set; } = true;

	// Token: 0x0600A9F9 RID: 43513 RVA: 0x001E9234 File Offset: 0x001E7434
	public virtual BaseNotificationView CreateView(GInterface483 viewFactory)
	{
		return viewFactory.CreateDefaultView(this);
	}

	// Token: 0x0600A9FA RID: 43514 RVA: 0x004FCB74 File Offset: 0x004FAD74
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
		{
			"Type",
			this.Type,
			"Time",
			this.Time,
			"Duration",
			this.Duration,
			"ShowNotification",
			this.ShowNotification
		});
	}

	// Token: 0x0600A9FB RID: 43515 RVA: 0x001E923D File Offset: 0x001E743D
	public NotificationAbstractClass()
	{
	}

	// Token: 0x04008952 RID: 35154
	[JsonProperty("type")]
	public ENotificationType Type;

	// Token: 0x04008953 RID: 35155
	[JsonProperty("time")]
	public float Time;

	// Token: 0x04008954 RID: 35156
	[JsonIgnore]
	public ENotificationDurationType Duration;

	// Token: 0x04008955 RID: 35157
	[JsonIgnore]
	public EUISoundType? SoundType;

	// Token: 0x04008956 RID: 35158
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
