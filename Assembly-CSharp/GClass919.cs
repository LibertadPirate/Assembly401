using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x020017B6 RID: 6070
public class GClass919 : GClass917
{
	// Token: 0x0600C0BB RID: 49339 RVA: 0x001F7CE0 File Offset: 0x001F5EE0
	public GClass919(ObservedPlayerView view, GClass2953 animationStateHashDictionary)
	{
		this.ObservedPlayerView_0 = view;
		this.Gclass2953_0 = animationStateHashDictionary;
	}

	// Token: 0x0600C0BC RID: 49340 RVA: 0x001F7CF6 File Offset: 0x001F5EF6
	public override bool SetMode(GClass917.EMode mode)
	{
		if (base.SetMode(mode))
		{
			GlobalEventHandlerClass.Instance.CreateCommonEvent<GClass3559>().Invoke(this.ObservedPlayerView_0.ProfileId, base.IsVisible);
			return true;
		}
		return false;
	}

	// Token: 0x0600C0BD RID: 49341 RVA: 0x0053C6B4 File Offset: 0x0053A8B4
	public void Initialize(HandsControllerClass handsController, PlayerBones playerBones)
	{
		this.HandsControllerClass = handsController;
		this.HandsControllerClass.OnChangeInHandItem += this.method_2;
		base.method_0(playerBones);
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3558>(new Action<GClass3558>(this.method_6));
	}

	// Token: 0x0600C0BE RID: 49342 RVA: 0x0053C704 File Offset: 0x0053A904
	public void method_2([TupleElementNames(new string[]
	{
		"item",
		"weapon"
	})] ValueTuple<Item, WeaponPrefab> prev, [TupleElementNames(new string[]
	{
		"item",
		"weapon"
	})] ValueTuple<Item, WeaponPrefab> next)
	{
		this.ApplyVisibleState();
		if (prev.Item2 != null)
		{
			Renderer[] renderers = prev.Item2.Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].forceRenderingOff = false;
			}
		}
		if (next.Item2 != null)
		{
			if (!this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
			{
				FirearmsAnimator firearmsAnimator = this.ObservedPlayerView_0.FirearmsAnimator;
				if (firearmsAnimator != null && firearmsAnimator.Animator.enabled != base.IsVisible)
				{
					firearmsAnimator.Animator.enabled = base.IsVisible;
				}
			}
			Renderer[] renderers = next.Item2.Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].forceRenderingOff = !base.IsVisible;
			}
		}
	}

	// Token: 0x0600C0BF RID: 49343 RVA: 0x0053C7C4 File Offset: 0x0053A9C4
	public override void ApplyVisibleState()
	{
		base.ApplyVisibleState();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.method_3(this.List_0, i, false);
		}
		this.List_0.Clear();
		bool isVisible = base.IsVisible;
		if (this.ObservedPlayerView_0.HealthController.IsAlive)
		{
			IAnimator bodyAnimatorCommon = this.ObservedPlayerView_0.GetBodyAnimatorCommon();
			if (bodyAnimatorCommon.enabled != isVisible)
			{
				bool flag = !bodyAnimatorCommon.enabled;
				bodyAnimatorCommon.enabled = isVisible;
				if (!this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
				{
					FirearmsAnimator firearmsAnimator = this.ObservedPlayerView_0.FirearmsAnimator;
					if (firearmsAnimator != null && firearmsAnimator.Animator.enabled != isVisible)
					{
						firearmsAnimator.Animator.enabled = isVisible;
					}
				}
				if (flag)
				{
					this.method_4();
					this.method_5();
				}
			}
			foreach (Collider collider in this.ObservedPlayerView_0.Colliders)
			{
				if (collider.enabled != isVisible)
				{
					collider.enabled = isVisible;
				}
			}
		}
		this.ObservedPlayerView_0.PlayerBody.GetRenderersNonAlloc(this.List_0);
		if (this.HandsControllerClass.CurrentWeaponPrefab != null)
		{
			Renderer[] renderers = this.HandsControllerClass.CurrentWeaponPrefab.Renderers;
			for (int k = 0; k < renderers.Length; k++)
			{
				this.List_0.Add(renderers[k]);
			}
		}
		for (int l = 0; l < this.List_0.Count; l++)
		{
			this.method_3(this.List_0, l, !isVisible);
		}
	}

	// Token: 0x0600C0C0 RID: 49344 RVA: 0x0053C954 File Offset: 0x0053AB54
	public void method_3(List<Renderer> renderers, int index, bool state)
	{
		try
		{
			if (renderers[index] == null)
			{
				Debug.LogError("Some renderers is null!!!");
			}
			else
			{
				renderers[index].forceRenderingOff = state;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			try
			{
				Debug.LogError("Cant set forceRenderingOff to " + renderers[index].transform.GetFullPath(false));
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
	}

	// Token: 0x0600C0C1 RID: 49345 RVA: 0x0053C9D8 File Offset: 0x0053ABD8
	public void method_4()
	{
		int stateNameHash = this.Gclass2953_0.Get(this.Int_0);
		this.ObservedPlayerView_0.BodyAnimator.Play(stateNameHash, 0, 0.1f);
	}

	// Token: 0x0600C0C2 RID: 49346 RVA: 0x001F7D24 File Offset: 0x001F5F24
	public void Apply(GStruct342 model)
	{
		this.Int_0 = model.StateAnimatorIndex;
	}

	// Token: 0x0600C0C3 RID: 49347 RVA: 0x0053CA10 File Offset: 0x0053AC10
	public void method_5()
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		FirearmsAnimator firearmsAnimator = this.ObservedPlayerView_0.FirearmsAnimator;
		if (firearmsAnimator == null)
		{
			return;
		}
		firearmsAnimator.Animator.Play(firearmsAnimator.FullIdleStateName, 1, 0.1f);
	}

	// Token: 0x0600C0C4 RID: 49348 RVA: 0x001F7D32 File Offset: 0x001F5F32
	public void Reset()
	{
		this.method_4();
		this.method_5();
	}

	// Token: 0x0600C0C5 RID: 49349 RVA: 0x001F7D40 File Offset: 0x001F5F40
	public override void Dispose()
	{
		this.HandsControllerClass.OnChangeInHandItem -= this.method_2;
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		base.Dispose();
	}

	// Token: 0x0600C0C6 RID: 49350 RVA: 0x001F7D70 File Offset: 0x001F5F70
	[CompilerGenerated]
	public void method_6(GClass3558 raisedEvent)
	{
		if (this.ObservedPlayerView_0.ProfileId == raisedEvent.ProfileId)
		{
			this.ApplyVisibleState();
		}
	}

	// Token: 0x04009901 RID: 39169
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x04009902 RID: 39170
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x04009903 RID: 39171
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04009904 RID: 39172
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009905 RID: 39173
	[NonSerialized]
	public GClass2953 Gclass2953_0;
}
