using System;
using System.Collections.Generic;
using AnimationEventSystem;
using EFT;
using EFT.ZombieEventsConsumers;

// Token: 0x0200112D RID: 4397
public class GClass2096 : IPlayerAnimatorEvents
{
	// Token: 0x170014C0 RID: 5312
	// (get) Token: 0x0600894C RID: 35148 RVA: 0x001D3B6D File Offset: 0x001D1D6D
	public IVaultingSoundsEvents VaultingSoundsEvents
	{
		get
		{
			return this.Gclass2102_0;
		}
	}

	// Token: 0x170014C1 RID: 5313
	// (get) Token: 0x0600894D RID: 35149 RVA: 0x001D3B75 File Offset: 0x001D1D75
	public IVaultingSoundsEvents SprintVaultSoundsEvents
	{
		get
		{
			return this.Gclass2101_0;
		}
	}

	// Token: 0x170014C2 RID: 5314
	// (get) Token: 0x0600894E RID: 35150 RVA: 0x001D3B7D File Offset: 0x001D1D7D
	public IVaultingSoundsEvents ClimbSoundsEvents
	{
		get
		{
			return this.Gclass2099_0;
		}
	}

	// Token: 0x170014C3 RID: 5315
	// (get) Token: 0x0600894F RID: 35151 RVA: 0x001D3B85 File Offset: 0x001D1D85
	public IDropBackPackEvents DropBackpackEvents
	{
		get
		{
			return this.Gclass2100_0;
		}
	}

	// Token: 0x170014C4 RID: 5316
	// (get) Token: 0x06008950 RID: 35152 RVA: 0x001D3B8D File Offset: 0x001D1D8D
	public IBipodToggleEvents BipodToggleEvents
	{
		get
		{
			return this.Gclass2098_0;
		}
	}

	// Token: 0x170014C5 RID: 5317
	// (get) Token: 0x06008951 RID: 35153 RVA: 0x001D3B95 File Offset: 0x001D1D95
	public IZombieFireBulletEvents ZombieFireBulletEvents
	{
		get
		{
			return this.Gclass2103_0;
		}
	}

	// Token: 0x170014C6 RID: 5318
	// (get) Token: 0x06008952 RID: 35154 RVA: 0x001D3B9D File Offset: 0x001D1D9D
	public IZombieFireEndEvents ZombieFireEndEvents
	{
		get
		{
			return this.Gclass2104_0;
		}
	}

	// Token: 0x170014C7 RID: 5319
	// (get) Token: 0x06008953 RID: 35155 RVA: 0x001D3BA5 File Offset: 0x001D1DA5
	public ILeftHandInteractionEvents LeftHandInteractionEvents
	{
		get
		{
			return this.Class1394_0;
		}
	}

	// Token: 0x06008954 RID: 35156 RVA: 0x004968F8 File Offset: 0x00494AF8
	public GClass2096()
	{
		this.Gclass2102_0 = new GClass2102();
		this.Gclass2101_0 = new GClass2101();
		this.Gclass2099_0 = new GClass2099();
		this.Gclass2100_0 = new GClass2100();
		this.Gclass2098_0 = new GClass2098();
		this.Gclass2103_0 = new GClass2103();
		this.Gclass2104_0 = new GClass2104();
		this.Class1394_0 = new Class1394();
		this.List_0 = new List<GInterface212>
		{
			this.Gclass2102_0,
			this.Gclass2101_0,
			this.Gclass2099_0,
			this.Gclass2100_0,
			this.Gclass2098_0,
			this.Gclass2103_0,
			this.Gclass2104_0,
			this.Class1394_0
		};
	}

	// Token: 0x06008955 RID: 35157 RVA: 0x004969D0 File Offset: 0x00494BD0
	public void DispatchEvents(int functionNameHash, AnimationEventParameter parameter)
	{
		using (List<GInterface212>.Enumerator enumerator = this.List_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Action<IAnimatorEventParameter> action;
				if (enumerator.Current.BindedFunctions.TryGetValue(functionNameHash, out action))
				{
					action(parameter);
				}
			}
		}
	}

	// Token: 0x04007271 RID: 29297
	[NonSerialized]
	public List<GInterface212> List_0;

	// Token: 0x04007272 RID: 29298
	[NonSerialized]
	public GClass2102 Gclass2102_0;

	// Token: 0x04007273 RID: 29299
	[NonSerialized]
	public GClass2101 Gclass2101_0;

	// Token: 0x04007274 RID: 29300
	[NonSerialized]
	public GClass2099 Gclass2099_0;

	// Token: 0x04007275 RID: 29301
	[NonSerialized]
	public GClass2100 Gclass2100_0;

	// Token: 0x04007276 RID: 29302
	[NonSerialized]
	public GClass2098 Gclass2098_0;

	// Token: 0x04007277 RID: 29303
	[NonSerialized]
	public GClass2103 Gclass2103_0;

	// Token: 0x04007278 RID: 29304
	[NonSerialized]
	public GClass2104 Gclass2104_0;

	// Token: 0x04007279 RID: 29305
	[NonSerialized]
	public Class1394 Class1394_0;
}
