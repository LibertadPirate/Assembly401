using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200061F RID: 1567
[DisallowMultipleComponent]
public class MagVisualController : WeaponModPoolObject
{
	// Token: 0x0600345D RID: 13405 RVA: 0x0033ED88 File Offset: 0x0033CF88
	public void method_1()
	{
		if (this.gclass772_0 == null)
		{
			List<Transform> list = TransformHelperClass.smethod_4(base.transform, "patron_", false, Array.Empty<string>());
			this.gclass772_0 = new GClass772[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				int id = int.Parse(transform.name.Replace("patron_", ""));
				this.gclass772_0[i] = new GClass772(transform, id);
			}
		}
		this.animation_0 = base.GetComponent<Animation>();
	}

	// Token: 0x0600345E RID: 13406 RVA: 0x001998F7 File Offset: 0x00197AF7
	public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent)
	{
		base.OnCreatePoolObject<TAssetPoolObject>(assetsPoolParent);
		this.method_1();
	}

	// Token: 0x0600345F RID: 13407 RVA: 0x00199906 File Offset: 0x00197B06
	public override void ReturnToPool()
	{
		this.ReturnAmmo();
		this.magazineItemClass = null;
		this.int_0 = -1;
		base.ReturnToPool();
	}

	// Token: 0x06003460 RID: 13408 RVA: 0x00199922 File Offset: 0x00197B22
	public void ReturnAmmo()
	{
		this.list_0.ForEach(new Action<AmmoPoolObject>(MagVisualController.Class430.class430_0.method_0));
		this.list_0.Clear();
	}

	// Token: 0x06003461 RID: 13409 RVA: 0x0033EE14 File Offset: 0x0033D014
	public void InitMagazine(MagazineItemClass mag, IPlayer player, bool isAnimated = true)
	{
		this.magazineItemClass = mag;
		this.bool_3 = isAnimated;
		if (mag.Count > 0)
		{
			for (int i = 0; i < this.gclass772_0.Length; i++)
			{
				GClass772 gclass = this.gclass772_0[i];
				if (gclass.Id > this.magazineItemClass.Count)
				{
					gclass.SetActive(false);
				}
				else
				{
					gclass.SetActive(true);
					AmmoItemClass bulletAtPosition = this.magazineItemClass.GetBulletAtPosition(this.magazineItemClass.Count - 1 - i);
					if (!Singleton<PoolManagerClass>.Instantiated)
					{
						return;
					}
					GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(bulletAtPosition, Player.GetVisibleToCamera(player), player, false);
					AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
					this.list_0.Add(component);
					if (component != null)
					{
						component.SetUsed(false);
					}
					gameObject.transform.SetParent(gclass.Transform, false);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
					gameObject.SetActive(true);
				}
			}
		}
		if (!this.bool_3)
		{
			this.method_3();
		}
		this.Update();
	}

	// Token: 0x06003462 RID: 13410 RVA: 0x0033EF3C File Offset: 0x0033D13C
	public void ObservedUpdate(int magCount)
	{
		if (this.magazineItemClass == null)
		{
			return;
		}
		bool flag;
		if ((flag = (this.animation_0 != null && this.bool_3)) && CameraClass.Instance.Distance(base.transform.position) > 10f)
		{
			flag = false;
		}
		if (this.animation_0 != null)
		{
			this.animation_0.enabled = flag;
		}
		if (flag)
		{
			this.method_2(magCount);
		}
		int num = this.gclass772_0.Length;
		for (int i = 0; i < num; i++)
		{
			GClass772 gclass = this.gclass772_0[i];
			if (gclass.Id > magCount && gclass.IsActive)
			{
				gclass.SetActive(false);
			}
		}
	}

	// Token: 0x06003463 RID: 13411 RVA: 0x0033EFE8 File Offset: 0x0033D1E8
	public virtual void Update()
	{
		if (this.magazineItemClass == null)
		{
			return;
		}
		int count = this.magazineItemClass.Count;
		bool flag;
		if ((flag = (this.animation_0 != null && this.bool_3)) && CameraClass.Instance.Distance(base.transform.position) > 10f)
		{
			flag = false;
		}
		if (this.animation_0 != null)
		{
			this.animation_0.enabled = flag;
		}
		if (flag)
		{
			this.method_3();
		}
		int num = this.gclass772_0.Length;
		for (int i = 0; i < num; i++)
		{
			GClass772 gclass = this.gclass772_0[i];
			if (gclass.Id > count && gclass.IsActive)
			{
				gclass.SetActive(false);
			}
		}
	}

	// Token: 0x06003464 RID: 13412 RVA: 0x0033F0A0 File Offset: 0x0033D2A0
	public void method_2(int magCount)
	{
		if (!(this.animation_0 == null) && this.magazineItemClass != null)
		{
			if (this.int_0 != magCount)
			{
				this.int_0 = magCount;
				foreach (object obj in this.animation_0)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = 0f;
					animationState.time = Mathf.Clamp((float)magCount * (1f / animationState.clip.frameRate), 0f, animationState.clip.length);
				}
				return;
			}
		}
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x0033F15C File Offset: 0x0033D35C
	public void method_3()
	{
		if (!(this.animation_0 == null) && this.magazineItemClass != null)
		{
			if (this.int_0 != this.magazineItemClass.Count)
			{
				this.int_0 = this.magazineItemClass.Count;
				foreach (object obj in this.animation_0)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = 0f;
					animationState.time = Mathf.Clamp((float)this.magazineItemClass.Count * (1f / animationState.clip.frameRate), 0f, animationState.clip.length);
				}
				return;
			}
		}
	}

	// Token: 0x04002898 RID: 10392
	private const string string_0 = "patron_";

	// Token: 0x04002899 RID: 10393
	private GClass772[] gclass772_0;

	// Token: 0x0400289A RID: 10394
	private MagazineItemClass magazineItemClass;

	// Token: 0x0400289B RID: 10395
	private List<AmmoPoolObject> list_0 = new List<AmmoPoolObject>();

	// Token: 0x0400289C RID: 10396
	private Animation animation_0;

	// Token: 0x0400289D RID: 10397
	private int int_0 = -1;

	// Token: 0x0400289E RID: 10398
	private bool bool_3;

	// Token: 0x020023D3 RID: 9171
	[CompilerGenerated]
	[Serializable]
	public class Class430
	{
		// Token: 0x06011261 RID: 70241 RVA: 0x002324A7 File Offset: 0x002306A7
		public void method_0(AmmoPoolObject ammo)
		{
			AssetPoolObject.ReturnToPool(ammo, true);
		}

		// Token: 0x0400D5A1 RID: 54689
		public static readonly MagVisualController.Class430 class430_0 = new MagVisualController.Class430();

		// Token: 0x0400D5A2 RID: 54690
		public static Action<AmmoPoolObject> action_0;
	}
}
