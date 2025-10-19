using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.Communications;
using Newtonsoft.Json;

// Token: 0x02001505 RID: 5381
public abstract class GClass2558 : GClass2557
{
	// Token: 0x170019E1 RID: 6625
	// (get) Token: 0x0600AAFC RID: 43772 RVA: 0x001E9D24 File Offset: 0x001E7F24
	// (set) Token: 0x0600AAFD RID: 43773 RVA: 0x001E9D2C File Offset: 0x001E7F2C
	[JsonIgnore]
	public bool Active { get; set; }

	// Token: 0x170019E2 RID: 6626
	// (get) Token: 0x0600AAFE RID: 43774 RVA: 0x001E9D35 File Offset: 0x001E7F35
	public override ENotificationIconType Icon
	{
		get
		{
			if (!this.Alert)
			{
				return ENotificationIconType.Hideout;
			}
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x0600AAFF RID: 43775 RVA: 0x001E9D43 File Offset: 0x001E7F43
	public GClass2558(EHideoutNotificationType eventType, Action onClick) : base(onClick)
	{
		this.Type = ENotificationType.Hideout;
		this.Init(eventType, onClick);
	}

	// Token: 0x0600AB00 RID: 43776 RVA: 0x004FE1A8 File Offset: 0x004FC3A8
	public void Init(EHideoutNotificationType eventType, Action onClick)
	{
		this.EventType = eventType;
		EHideoutNotificationType eventType2 = this.EventType;
		if (eventType2 - EHideoutNotificationType.FuelIsLow <= 1)
		{
			this.Alert = true;
		}
		this.Duration = ENotificationDurationType.Long;
		base.method_0(onClick);
	}

	// Token: 0x0600AB01 RID: 43777 RVA: 0x001E9D5C File Offset: 0x001E7F5C
	public override void OnClick()
	{
		base.OnClick();
		this.Hide();
	}

	// Token: 0x0600AB02 RID: 43778 RVA: 0x004FE1E0 File Offset: 0x004FC3E0
	public void Show()
	{
		GClass2558.Struct773 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass2558_0 = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass2558.Struct773>(ref @struct);
	}

	// Token: 0x0600AB03 RID: 43779 RVA: 0x001E9D6A File Offset: 0x001E7F6A
	public void Hide()
	{
		if (!this.Active)
		{
			return;
		}
		this.Active = false;
		BindableEvent onRemove = this.OnRemove;
		if (onRemove == null)
		{
			return;
		}
		onRemove.Invoke();
	}

	// Token: 0x040089C2 RID: 35266
	[JsonProperty("alert")]
	public bool Alert;

	// Token: 0x040089C3 RID: 35267
	[JsonProperty("eventType")]
	public EHideoutNotificationType EventType;

	// Token: 0x040089C4 RID: 35268
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
