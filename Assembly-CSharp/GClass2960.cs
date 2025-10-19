using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001792 RID: 6034
public class GClass2960 : IDisposable
{
	// Token: 0x17001E46 RID: 7750
	// (get) Token: 0x0600BE36 RID: 48694 RVA: 0x001F6326 File Offset: 0x001F4526
	// (set) Token: 0x0600BE37 RID: 48695 RVA: 0x001F632E File Offset: 0x001F452E
	public bool IsVisible { get; set; } = true;

	// Token: 0x0600BE38 RID: 48696 RVA: 0x00534A18 File Offset: 0x00532C18
	public GClass2960(ObservedPlayerView view, ObservedCorpse corpse, HandsControllerClass handsController)
	{
		this.ObservedPlayerView_0 = view;
		this.ObservedCorpse_0 = corpse;
		this.HandsControllerClass = handsController;
		this.Gclass999_0 = new GClass999(this.ObservedPlayerView_0.PlayerBones.Spine3.Original, EFTHardSettings.Instance.CULLING_PLAYER_SPHERE_DEAD_BODY_RADIUS, EFTHardSettings.Instance.CULLING_PLAYER_DEAD_BODY_DISTANCE);
		this.Gclass999_0.OnVisibilityChanged += this.method_0;
		this.HandsControllerClass.OnUnequipWeaponFromDeadBody += this.method_1;
		this.Gclass999_0.Register();
		this.method_2();
	}

	// Token: 0x0600BE39 RID: 48697 RVA: 0x001F6337 File Offset: 0x001F4537
	public void method_0(bool value)
	{
		this.Bool_2 = value;
	}

	// Token: 0x0600BE3A RID: 48698 RVA: 0x001F6340 File Offset: 0x001F4540
	public void method_1()
	{
		this.method_2();
	}

	// Token: 0x0600BE3B RID: 48699 RVA: 0x00534AD4 File Offset: 0x00532CD4
	public void method_2()
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (this.List_0[i] != null)
			{
				this.List_0[i].forceRenderingOff = false;
			}
		}
		this.List_0.Clear();
		bool isVisible = this.IsVisible;
		this.ObservedPlayerView_0.PlayerBody.GetRenderersNonAlloc(this.List_0);
		if (this.HandsControllerClass.CurrentWeaponPrefab != null)
		{
			for (int j = 0; j < this.HandsControllerClass.CurrentWeaponPrefab.Renderers.Length; j++)
			{
				this.List_0.Add(this.HandsControllerClass.CurrentWeaponPrefab.Renderers[j]);
			}
		}
		for (int k = 0; k < this.List_0.Count; k++)
		{
			if (this.List_0[k] != null)
			{
				this.List_0[k].forceRenderingOff = !isVisible;
			}
		}
	}

	// Token: 0x0600BE3C RID: 48700 RVA: 0x00534BD4 File Offset: 0x00532DD4
	public void ManulUpdate(float dt)
	{
		if (!this.Bool_0)
		{
			this.Gclass999_0.CustomUpdate();
		}
		if (!this.Bool_0 && this.ObservedCorpse_0.IsDone)
		{
			this.Bool_0 = true;
		}
		if (this.Bool_2 != this.IsVisible)
		{
			this.IsVisible = this.Bool_2;
			this.method_2();
		}
	}

	// Token: 0x0600BE3D RID: 48701 RVA: 0x00534C30 File Offset: 0x00532E30
	public void Dispose()
	{
		this.Gclass999_0.OnVisibilityChanged -= this.method_0;
		this.HandsControllerClass.OnUnequipWeaponFromDeadBody -= this.method_1;
		GClass999 gclass999_ = this.Gclass999_0;
		if (gclass999_ != null)
		{
			gclass999_.Dispose();
		}
		this.Gclass999_0 = null;
		this.IsVisible = false;
		this.method_2();
	}

	// Token: 0x040097A9 RID: 38825
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040097AA RID: 38826
	[NonSerialized]
	public GClass999 Gclass999_0;

	// Token: 0x040097AB RID: 38827
	[NonSerialized]
	public ObservedCorpse ObservedCorpse_0;

	// Token: 0x040097AC RID: 38828
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x040097AD RID: 38829
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040097AE RID: 38830
	[NonSerialized]
	public List<Renderer> List_0 = new List<Renderer>(256);

	// Token: 0x040097AF RID: 38831
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040097B0 RID: 38832
	[NonSerialized]
	public bool Bool_2 = true;
}
