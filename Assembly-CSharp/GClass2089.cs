using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

// Token: 0x0200111F RID: 4383
public class GClass2089 : GClass2088
{
	// Token: 0x170014B5 RID: 5301
	// (get) Token: 0x0600889E RID: 34974 RVA: 0x001D2F75 File Offset: 0x001D1175
	public virtual int MagazineCount
	{
		get
		{
			return this.MagazineItemClass.Count;
		}
	}

	// Token: 0x0600889F RID: 34975 RVA: 0x001D2F82 File Offset: 0x001D1182
	public override void Update()
	{
		this.method_1();
	}

	// Token: 0x060088A0 RID: 34976 RVA: 0x00495744 File Offset: 0x00493944
	public override void CacheDataTransforms()
	{
		if (this.Gclass772_0 == null)
		{
			List<Transform> list = TransformHelperClass.smethod_4(this.GameObject_0.transform, "patron_", false, Array.Empty<string>());
			list.Reverse();
			this.Gclass772_0 = new GClass772[list.Count];
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i];
				int id = int.Parse(transform.name.Replace("patron_", ""));
				this.Gclass772_0[i] = new GClass772(transform, id);
			}
		}
		if (this.Gclass772_1 == null)
		{
			List<Transform> list2 = TransformHelperClass.smethod_4(this.GameObject_0.transform, "empty_link_", false, Array.Empty<string>());
			this.Gclass772_1 = new GClass772[list2.Count];
			for (int j = 0; j < this.Gclass772_1.Length; j++)
			{
				Transform transform2 = list2[j];
				int id2 = int.Parse(transform2.name.Replace("empty_link_", ""));
				this.Gclass772_1[j] = new GClass772(transform2, id2);
			}
		}
	}

	// Token: 0x060088A1 RID: 34977 RVA: 0x0049585C File Offset: 0x00493A5C
	public override void InitializeVisualOnStart()
	{
		this.BeltDetachablePartSpawner_0 = this.GameObject_0.GetComponent<BeltDetachablePartSpawner>();
		this.Bool_1 = (this.BeltDetachablePartSpawner_0 != null);
		this.method_0();
		this.Int_1 = this.MagazineItemClass.Count;
		this.Int_3 = this.MagazineItemClass.BeltMagazineRefreshCount;
		this.Int_2 = 0;
		this.RefreshVisualParts();
		this.Update();
	}

	// Token: 0x060088A2 RID: 34978 RVA: 0x004958C8 File Offset: 0x00493AC8
	public override void RefreshVisualParts()
	{
		for (int i = 0; i < this.Gclass772_1.Length; i++)
		{
			this.Gclass772_1[i].SetActive(false);
		}
	}

	// Token: 0x060088A3 RID: 34979 RVA: 0x001D2F8A File Offset: 0x001D118A
	public override void ReturnVisualPartsToPool()
	{
		this.List_0.ForEach(new Action<AmmoPoolObject>(GClass2089.Class1392.class1392_0.method_0));
		this.List_0.Clear();
	}

	// Token: 0x060088A4 RID: 34980 RVA: 0x001D2FC1 File Offset: 0x001D11C1
	public override void Reset()
	{
		this.MagazineItemClass = null;
		this.Int_0 = -1;
		this.List_0.Clear();
		base.Reset();
	}

	// Token: 0x060088A5 RID: 34981 RVA: 0x004958F8 File Offset: 0x00493AF8
	public void method_0()
	{
		if (this.MagazineItemClass != null && this.MagazineCount > 0)
		{
			for (int i = 0; i < this.Gclass772_0.Length; i++)
			{
				GClass772 gclass = this.Gclass772_0[i];
				if (gclass.Id > this.MagazineCount)
				{
					gclass.SetActive(false);
				}
				else
				{
					gclass.SetActive(true);
					AmmoItemClass bulletAtPosition = this.MagazineItemClass.GetBulletAtPosition(this.MagazineCount - 1 - i);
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
			return;
		}
	}

	// Token: 0x060088A6 RID: 34982 RVA: 0x004959F8 File Offset: 0x00493BF8
	public void method_1()
	{
		if (this.MagazineItemClass == null)
		{
			return;
		}
		int num = this.Int_1 - this.MagazineCount;
		if (num <= this.Int_2)
		{
			return;
		}
		int updatesCount = num - this.Int_2;
		this.method_2(updatesCount);
		this.method_3();
	}

	// Token: 0x060088A7 RID: 34983 RVA: 0x00495A40 File Offset: 0x00493C40
	public void method_2(int updatesCount)
	{
		for (int i = 0; i < updatesCount; i++)
		{
			this.method_4(this.Int_2);
			this.method_6();
			this.Int_2++;
		}
	}

	// Token: 0x060088A8 RID: 34984 RVA: 0x001D2FE2 File Offset: 0x001D11E2
	public void method_3()
	{
		if (this.Int_2 < this.Int_3)
		{
			return;
		}
		this.RefreshVisualParts();
		this.method_5();
		this.Int_1 = this.MagazineCount;
		this.Int_2 = 0;
	}

	// Token: 0x060088A9 RID: 34985 RVA: 0x001D3017 File Offset: 0x001D1217
	public void method_4(int index)
	{
		if (index >= this.Gclass772_1.Length)
		{
			return;
		}
		this.Gclass772_1[index].SetActive(true);
	}

	// Token: 0x060088AA RID: 34986 RVA: 0x001D3033 File Offset: 0x001D1233
	public void method_5()
	{
		if (this.Bool_1)
		{
			this.BeltDetachablePartSpawner_0.SpawnBeltDetachablePart();
		}
	}

	// Token: 0x060088AB RID: 34987 RVA: 0x00495A7C File Offset: 0x00493C7C
	public void method_6()
	{
		AssetPoolObject.ReturnToPool(this.List_0[0], true);
		this.List_0.RemoveAt(0);
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].transform.SetParent(this.Gclass772_0[i].Transform, false);
			this.List_0[i].transform.localPosition = Vector3.zero;
		}
		int num = this.List_0.Count - 1;
		if (this.List_0.Count < this.MagazineCount)
		{
			AmmoItemClass bulletAtPosition = this.MagazineItemClass.GetBulletAtPosition(this.GetBulletPositionForSpawnInBelt());
			Transform transform = this.Gclass772_0[num].Transform;
			GameObject gameObject = Singleton<PoolManagerClass>.Instance.CreateItem(bulletAtPosition, false);
			AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
			this.List_0.Add(component);
			if (component != null)
			{
				component.SetUsed(false);
			}
			gameObject.transform.SetParent(transform, false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
			gameObject.SetActive(true);
		}
	}

	// Token: 0x060088AC RID: 34988 RVA: 0x001D3048 File Offset: 0x001D1248
	public virtual int GetBulletPositionForSpawnInBelt()
	{
		return this.MagazineItemClass.Count - this.List_0.Count;
	}

	// Token: 0x040071C8 RID: 29128
	[NonSerialized]
	public GClass772[] Gclass772_0;

	// Token: 0x040071C9 RID: 29129
	[NonSerialized]
	public GClass772[] Gclass772_1;

	// Token: 0x040071CA RID: 29130
	[NonSerialized]
	public List<AmmoPoolObject> List_0 = new List<AmmoPoolObject>();

	// Token: 0x040071CB RID: 29131
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x040071CC RID: 29132
	[NonSerialized]
	public int Int_1;

	// Token: 0x040071CD RID: 29133
	[NonSerialized]
	public int Int_2;

	// Token: 0x040071CE RID: 29134
	[NonSerialized]
	public int Int_3;

	// Token: 0x040071CF RID: 29135
	[NonSerialized]
	public BeltDetachablePartSpawner BeltDetachablePartSpawner_0;

	// Token: 0x040071D0 RID: 29136
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040071D1 RID: 29137
	[NonSerialized]
	public const string String_1 = "empty_link_";

	// Token: 0x02002A15 RID: 10773
	[CompilerGenerated]
	[Serializable]
	public class Class1392
	{
		// Token: 0x06012894 RID: 75924 RVA: 0x00241AE6 File Offset: 0x0023FCE6
		public void method_0(AmmoPoolObject ammo)
		{
			AssetPoolObject.ReturnToPool(ammo, true);
		}

		// Token: 0x0400EF8E RID: 61326
		public static readonly GClass2089.Class1392 class1392_0 = new GClass2089.Class1392();

		// Token: 0x0400EF8F RID: 61327
		public static Action<AmmoPoolObject> action_0;
	}
}
