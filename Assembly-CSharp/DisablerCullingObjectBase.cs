using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x02000953 RID: 2387
[GAttribute8(21000)]
public abstract class DisablerCullingObjectBase : UpdateInEditorSystemComponent<DisablerCullingObjectBase>, IBotController
{
	// Token: 0x17000B67 RID: 2919
	// (get) Token: 0x06004D9B RID: 19867 RVA: 0x001ABA58 File Offset: 0x001A9C58
	public virtual bool HasEntered
	{
		get
		{
			return this._enteredColliders.Count > 0 && this._enteredInverseColliders.Count == 0;
		}
	}

	// Token: 0x06004D9C RID: 19868 RVA: 0x001ABA78 File Offset: 0x001A9C78
	public virtual void OnPreProcess()
	{
		this.PrepareCullingObject();
	}

	// Token: 0x06004D9D RID: 19869 RVA: 0x001ABA80 File Offset: 0x001A9C80
	public void CollidersNullCheck()
	{
		this.CollidersNullCheck(ref this._colliders);
		this.CollidersNullCheck(ref this._inverseColliders);
	}

	// Token: 0x06004D9E RID: 19870 RVA: 0x003B6424 File Offset: 0x003B4624
	public void CollidersNullCheck(ref List<Collider> colliders)
	{
		if (colliders != null)
		{
			for (int i = colliders.Count - 1; i >= 0; i--)
			{
				if (colliders[i] == null)
				{
					colliders.RemoveAt(i);
				}
			}
			return;
		}
		colliders = new List<Collider>();
	}

	// Token: 0x06004D9F RID: 19871 RVA: 0x001ABA9A File Offset: 0x001A9C9A
	public override void OnEnable()
	{
		base.OnEnable();
	}

	// Token: 0x06004DA0 RID: 19872 RVA: 0x001ABAA2 File Offset: 0x001A9CA2
	public virtual void Awake()
	{
		this.Validate();
		this._updateComponentsStatus = true;
	}

	// Token: 0x06004DA1 RID: 19873 RVA: 0x001ABAB1 File Offset: 0x001A9CB1
	public virtual void PrepareCullingObject()
	{
		this.CollidersNullCheck();
	}

	// Token: 0x06004DA2 RID: 19874 RVA: 0x003B646C File Offset: 0x003B466C
	public override void OnDestroy()
	{
		base.OnDestroy();
		foreach (ColliderReporter colliderReporter in this._colliderReporters)
		{
			colliderReporter.OnTriggerEnterEvent -= this.OnTriggerEnterEvent;
			colliderReporter.OnTriggerExitEvent -= this.OnTriggerExitEvent;
			colliderReporter.RemoveOwner(this);
		}
		this._colliderReporters.Clear();
	}

	// Token: 0x06004DA3 RID: 19875 RVA: 0x001ABAB9 File Offset: 0x001A9CB9
	public override void ManualUpdate(float dt)
	{
		if (this._updateComponentsStatus)
		{
			this.SetComponentsEnabled(this.HasEntered);
			this._updateComponentsStatus = false;
		}
	}

	// Token: 0x06004DA4 RID: 19876
	public abstract void SetComponentsEnabled(bool hasEntered);

	// Token: 0x06004DA5 RID: 19877 RVA: 0x001ABAD6 File Offset: 0x001A9CD6
	public void OnValidate()
	{
		this.Validate();
	}

	// Token: 0x06004DA6 RID: 19878 RVA: 0x001ABADE File Offset: 0x001A9CDE
	public virtual void Validate()
	{
		this.method_0(this._colliders, this._colliderReporters, false);
		this.method_0(this._inverseColliders, this._inverseColliderReporters, true);
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x003B64F8 File Offset: 0x003B46F8
	public void method_0(List<Collider> colliders, List<ColliderReporter> colliderReporters, bool inverse)
	{
		if (colliders == null)
		{
			return;
		}
		colliderReporters.Clear();
		for (int i = 0; i < colliders.Count; i++)
		{
			Collider collider = colliders[i];
			if (!(collider == null))
			{
				ColliderReporter orAddComponent = collider.gameObject.GetOrAddComponent<ColliderReporter>();
				orAddComponent.OnTriggerEnterEvent -= this.OnTriggerEnterEvent;
				orAddComponent.OnTriggerExitEvent -= this.OnTriggerExitEvent;
				orAddComponent.OnTriggerEnterEvent += this.OnTriggerEnterEvent;
				orAddComponent.OnTriggerExitEvent += this.OnTriggerExitEvent;
				orAddComponent.AddOwner(this);
				orAddComponent.IsInverse = inverse;
				if (colliderReporters.IndexOf(orAddComponent) == -1)
				{
					colliderReporters.Add(orAddComponent);
				}
				if (collider.gameObject.layer != LayerMaskClass.DisablerCullingObjectLayer)
				{
					collider.gameObject.layer = LayerMaskClass.DisablerCullingObjectLayer;
				}
				if (!collider.isTrigger)
				{
					collider.isTrigger = true;
				}
			}
		}
	}

	// Token: 0x06004DA8 RID: 19880 RVA: 0x003B65E4 File Offset: 0x003B47E4
	public bool IsRightCollider(Collider col)
	{
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
		return playerByCollider != null && playerByCollider.IsYourPlayer;
	}

	// Token: 0x06004DA9 RID: 19881 RVA: 0x001ABB06 File Offset: 0x001A9D06
	public virtual void OnTriggerEnterEvent(ColliderReporter colliderReporter, Collider collider)
	{
		if (colliderReporter.IsInverse)
		{
			this.method_1(this._enteredInverseColliders, colliderReporter, collider);
			return;
		}
		this.method_1(this._enteredColliders, colliderReporter, collider);
	}

	// Token: 0x06004DAA RID: 19882 RVA: 0x001ABB2D File Offset: 0x001A9D2D
	public void method_1(List<ColliderReporter> enteredColliders, ColliderReporter colliderReporter, Collider collider)
	{
		if (!enteredColliders.Contains(colliderReporter) && this.IsRightCollider(collider))
		{
			bool hasEntered = this.HasEntered;
			enteredColliders.Add(colliderReporter);
			if (hasEntered != this.HasEntered)
			{
				this.UpdateComponentsStatusOnUpdate();
			}
		}
	}

	// Token: 0x06004DAB RID: 19883 RVA: 0x001ABB5C File Offset: 0x001A9D5C
	public virtual void OnTriggerExitEvent(ColliderReporter colliderReporter, Collider collider)
	{
		if (colliderReporter.IsInverse)
		{
			this.method_2(this._enteredInverseColliders, colliderReporter, collider);
			return;
		}
		this.method_2(this._enteredColliders, colliderReporter, collider);
	}

	// Token: 0x06004DAC RID: 19884 RVA: 0x001ABB83 File Offset: 0x001A9D83
	public void method_2(List<ColliderReporter> enteredColliders, ColliderReporter colliderReporter, Collider collider)
	{
		if (enteredColliders.Contains(colliderReporter) && this.IsRightCollider(collider))
		{
			bool hasEntered = this.HasEntered;
			enteredColliders.Remove(colliderReporter);
			if (hasEntered != this.HasEntered)
			{
				this.UpdateComponentsStatusOnUpdate();
			}
		}
	}

	// Token: 0x06004DAD RID: 19885 RVA: 0x001ABBB3 File Offset: 0x001A9DB3
	public virtual void UpdateComponentsStatusOnUpdate()
	{
		this._updateComponentsStatus = true;
	}

	// Token: 0x06004DAE RID: 19886 RVA: 0x001ABBBC File Offset: 0x001A9DBC
	public DisablerCullingObjectBase()
	{
	}

	// Token: 0x040044D0 RID: 17616
	[SerializeField]
	protected List<Collider> _colliders;

	// Token: 0x040044D1 RID: 17617
	[SerializeField]
	protected List<Collider> _inverseColliders;

	// Token: 0x040044D2 RID: 17618
	protected List<ColliderReporter> _enteredColliders = new List<ColliderReporter>(4);

	// Token: 0x040044D3 RID: 17619
	protected List<ColliderReporter> _enteredInverseColliders = new List<ColliderReporter>(4);

	// Token: 0x040044D4 RID: 17620
	protected List<ColliderReporter> _colliderReporters = new List<ColliderReporter>(4);

	// Token: 0x040044D5 RID: 17621
	protected List<ColliderReporter> _inverseColliderReporters = new List<ColliderReporter>(4);

	// Token: 0x040044D6 RID: 17622
	protected bool _updateComponentsStatus;
}
