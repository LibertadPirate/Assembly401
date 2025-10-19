using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x02001123 RID: 4387
public class GClass2091 : GClass2088
{
	// Token: 0x060088BF RID: 35007 RVA: 0x001D3168 File Offset: 0x001D1368
	public override void Update()
	{
		this.method_1();
	}

	// Token: 0x060088C0 RID: 35008 RVA: 0x00495BB8 File Offset: 0x00493DB8
	public override void CacheDataTransforms()
	{
		if (this.Gclass772_0 != null)
		{
			return;
		}
		List<Transform> list = TransformHelperClass.smethod_4(this.GameObject_0.transform, "patron_", false, Array.Empty<string>());
		this.Gclass772_0 = new GClass772[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			Transform transform = list[i];
			int id = int.Parse(transform.name.Replace("patron_", ""));
			this.Gclass772_0[i] = new GClass772(transform, id);
		}
	}

	// Token: 0x060088C1 RID: 35009 RVA: 0x001D3170 File Offset: 0x001D1370
	public override void InitializeVisualOnStart()
	{
		if (GClass2091.Int_1 == 0)
		{
			GClass2091.Int_1 = 1;
			this.Int_2 = 1;
		}
		else
		{
			GClass2091.Int_1 = 0;
			this.Int_2 = 0;
		}
		this.method_0();
		if (!this.Bool_0)
		{
			this.RefreshVisualParts();
		}
		this.Update();
	}

	// Token: 0x060088C2 RID: 35010 RVA: 0x001D31AF File Offset: 0x001D13AF
	public override void ReturnVisualPartsToPool()
	{
		this.List_0.ForEach(new Action<AmmoPoolObject>(GClass2091.Class1393.class1393_0.method_0));
		this.List_0.Clear();
	}

	// Token: 0x060088C3 RID: 35011 RVA: 0x001D31E6 File Offset: 0x001D13E6
	public override void Reset()
	{
		this.MagazineItemClass = null;
		this.Int_0 = -1;
		this.List_0.Clear();
		this.Animation_0 = null;
		base.Reset();
	}

	// Token: 0x060088C4 RID: 35012 RVA: 0x00495C40 File Offset: 0x00493E40
	public override void RefreshVisualParts()
	{
		if (!(this.Animation_0 == null) && this.MagazineItemClass != null)
		{
			if (this.Int_0 != this.MagazineItemClass.Count)
			{
				this.Int_0 = this.MagazineItemClass.Count;
				foreach (object obj in this.Animation_0)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = 0f;
					animationState.time = Mathf.Clamp((float)this.MagazineItemClass.Count * (1f / animationState.clip.frameRate), 0f, animationState.clip.length);
				}
				return;
			}
		}
	}

	// Token: 0x060088C5 RID: 35013 RVA: 0x00495D20 File Offset: 0x00493F20
	public void method_0()
	{
		if (this.MagazineItemClass.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < this.Gclass772_0.Length; i++)
		{
			GClass772 gclass = this.Gclass772_0[i];
			if (gclass.Id > this.MagazineItemClass.Count)
			{
				gclass.SetActive(false);
			}
			else
			{
				gclass.SetActive(true);
				AmmoItemClass bulletAtPosition = this.MagazineItemClass.GetBulletAtPosition(this.MagazineItemClass.Count - 1 - i);
				if (!Singleton<PoolManagerClass>.Instantiated)
				{
					return;
				}
				GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(bulletAtPosition, false);
				AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
				this.List_0.Add(component);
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

	// Token: 0x060088C6 RID: 35014 RVA: 0x001D320E File Offset: 0x001D140E
	public void method_1()
	{
		if (this.MagazineItemClass == null)
		{
			return;
		}
		this.method_2();
		this.method_3();
	}

	// Token: 0x060088C7 RID: 35015 RVA: 0x00495E20 File Offset: 0x00494020
	public void method_2()
	{
	}

	// Token: 0x060088C8 RID: 35016 RVA: 0x00495E30 File Offset: 0x00494030
	public void method_3()
	{
		if (Time.frameCount % 2 != this.Int_2)
		{
			return;
		}
		int num = this.Gclass772_0.Length;
		int count = this.MagazineItemClass.Count;
		for (int i = 0; i < num; i++)
		{
			GClass772 gclass = this.Gclass772_0[i];
			if (gclass.Id > count && gclass.IsActive)
			{
				gclass.SetActive(false);
			}
		}
	}

	// Token: 0x040071D8 RID: 29144
	[NonSerialized]
	public const float Float_0 = 100f;

	// Token: 0x040071D9 RID: 29145
	[NonSerialized]
	public GClass772[] Gclass772_0;

	// Token: 0x040071DA RID: 29146
	[NonSerialized]
	public List<AmmoPoolObject> List_0 = new List<AmmoPoolObject>();

	// Token: 0x040071DB RID: 29147
	[NonSerialized]
	public Animation Animation_0;

	// Token: 0x040071DC RID: 29148
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x040071DD RID: 29149
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040071DE RID: 29150
	[NonSerialized]
	public int Int_2;

	// Token: 0x02002A16 RID: 10774
	[CompilerGenerated]
	[Serializable]
	public class Class1393
	{
		// Token: 0x06012897 RID: 75927 RVA: 0x00241B03 File Offset: 0x0023FD03
		public void method_0(AmmoPoolObject ammo)
		{
			AssetPoolObject.ReturnToPool(ammo, true);
		}

		// Token: 0x0400EF90 RID: 61328
		public static readonly GClass2091.Class1393 class1393_0 = new GClass2091.Class1393();

		// Token: 0x0400EF91 RID: 61329
		public static Action<AmmoPoolObject> action_0;
	}
}
