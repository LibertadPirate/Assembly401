using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using EFT.Hideout;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020013D7 RID: 5079
public abstract class ProductionBuildAbstractClass
{
	// Token: 0x14000272 RID: 626
	// (add) Token: 0x0600A35F RID: 41823 RVA: 0x004EC008 File Offset: 0x004EA208
	// (remove) Token: 0x0600A360 RID: 41824 RVA: 0x004EC040 File Offset: 0x004EA240
	public event Action<ProductionBuildAbstractClass> OnAddToFavorite
	{
		[CompilerGenerated]
		add
		{
			Action<ProductionBuildAbstractClass> action = this.action_0;
			Action<ProductionBuildAbstractClass> action2;
			do
			{
				action2 = action;
				Action<ProductionBuildAbstractClass> value2 = (Action<ProductionBuildAbstractClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ProductionBuildAbstractClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ProductionBuildAbstractClass> action = this.action_0;
			Action<ProductionBuildAbstractClass> action2;
			do
			{
				action2 = action;
				Action<ProductionBuildAbstractClass> value2 = (Action<ProductionBuildAbstractClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ProductionBuildAbstractClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000273 RID: 627
	// (add) Token: 0x0600A361 RID: 41825 RVA: 0x004EC078 File Offset: 0x004EA278
	// (remove) Token: 0x0600A362 RID: 41826 RVA: 0x004EC0B0 File Offset: 0x004EA2B0
	public event Action<ProductionBuildAbstractClass> OnRemoveFromFavorite
	{
		[CompilerGenerated]
		add
		{
			Action<ProductionBuildAbstractClass> action = this.action_1;
			Action<ProductionBuildAbstractClass> action2;
			do
			{
				action2 = action;
				Action<ProductionBuildAbstractClass> value2 = (Action<ProductionBuildAbstractClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ProductionBuildAbstractClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ProductionBuildAbstractClass> action = this.action_1;
			Action<ProductionBuildAbstractClass> action2;
			do
			{
				action2 = action;
				Action<ProductionBuildAbstractClass> value2 = (Action<ProductionBuildAbstractClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ProductionBuildAbstractClass>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001835 RID: 6197
	// (get) Token: 0x0600A363 RID: 41827 RVA: 0x001E483B File Offset: 0x001E2A3B
	public bool HasRequirements
	{
		get
		{
			return this.requirements != null && this.requirements.Length != 0;
		}
	}

	// Token: 0x17001836 RID: 6198
	// (get) Token: 0x0600A364 RID: 41828 RVA: 0x004EC0E8 File Offset: 0x004EA2E8
	public int FavoriteIndex
	{
		get
		{
			int result;
			if (!PlayerPrefHelperClass.TryGetFavoriteIndex(this._id, out result))
			{
				return int.MaxValue;
			}
			return result;
		}
	}

	// Token: 0x17001837 RID: 6199
	// (get) Token: 0x0600A365 RID: 41829 RVA: 0x004EC10C File Offset: 0x004EA30C
	// (set) Token: 0x0600A366 RID: 41830 RVA: 0x004EC128 File Offset: 0x004EA328
	public bool FavoriteScheme
	{
		get
		{
			int num;
			return PlayerPrefHelperClass.TryGetFavoriteIndex(this._id, out num);
		}
		set
		{
			if (value == this.FavoriteScheme)
			{
				return;
			}
			if (value)
			{
				Action<ProductionBuildAbstractClass> action = this.action_0;
				if (action != null)
				{
					action(this);
				}
				PlayerPrefHelperClass.AddFavoriteScheme(this._id);
				return;
			}
			Action<ProductionBuildAbstractClass> action2 = this.action_1;
			if (action2 != null)
			{
				action2(this);
			}
			PlayerPrefHelperClass.DeleteFavoriteScheme(this._id);
		}
	}

	// Token: 0x17001838 RID: 6200
	// (get) Token: 0x0600A367 RID: 41831 RVA: 0x001E4851 File Offset: 0x001E2A51
	public IEnumerable<ItemRequirement> RequiredItems
	{
		get
		{
			return this.requirements.OfType<ItemRequirement>();
		}
	}

	// Token: 0x17001839 RID: 6201
	// (get) Token: 0x0600A368 RID: 41832 RVA: 0x001E485E File Offset: 0x001E2A5E
	public virtual EOwnerType SchemeOwnerType
	{
		get
		{
			return EOwnerType.HideoutProduction;
		}
	}

	// Token: 0x0600A369 RID: 41833 RVA: 0x004EC180 File Offset: 0x004EA380
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		if (this.requirements == null)
		{
			this.requirements = new Requirement[0];
		}
		this.method_1();
		this.method_2();
		Array.Sort<Requirement>(this.requirements, new Comparison<Requirement>(ProductionBuildAbstractClass.Class1952.class1952_0.method_0));
	}

	// Token: 0x0600A36A RID: 41834 RVA: 0x001E4861 File Offset: 0x001E2A61
	public GClass2438 GetProducingItem(float speedCoefficient, float reductionCoefficient = 1f)
	{
		return new GClass2438(this._id, this.productionTime * reductionCoefficient, speedCoefficient);
	}

	// Token: 0x0600A36B RID: 41835 RVA: 0x004EC1D8 File Offset: 0x004EA3D8
	public void method_1()
	{
		ProductionBuildAbstractClass.HashSet_0.Clear();
		Requirement[] array = this.requirements;
		for (int i = 0; i < array.Length; i++)
		{
			ItemRequirement itemRequirement = array[i] as ItemRequirement;
			if (itemRequirement != null && !ProductionBuildAbstractClass.HashSet_0.Add(itemRequirement.TemplateId))
			{
				Debug.LogError("Scheme(" + this._id + ") requirements have duplicated TemplateId:" + itemRequirement.TemplateId);
			}
		}
		ProductionBuildAbstractClass.HashSet_0.Clear();
	}

	// Token: 0x0600A36C RID: 41836 RVA: 0x004EC24C File Offset: 0x004EA44C
	public void method_2()
	{
		Requirement[] array = this.requirements;
		for (int i = 0; i < array.Length; i++)
		{
			AreaRequirement areaRequirement = array[i] as AreaRequirement;
			if (areaRequirement != null)
			{
				this.Level = areaRequirement.RequiredLevel;
			}
		}
	}

	// Token: 0x0600A36D RID: 41837 RVA: 0x001E4877 File Offset: 0x001E2A77
	public ProductionBuildAbstractClass()
	{
	}

	// Token: 0x040084A7 RID: 33959
	[CompilerGenerated]
	private Action<ProductionBuildAbstractClass> action_0;

	// Token: 0x040084A8 RID: 33960
	[CompilerGenerated]
	private Action<ProductionBuildAbstractClass> action_1;

	// Token: 0x040084A9 RID: 33961
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x040084AA RID: 33962
	[JsonProperty("_id")]
	public string _id;

	// Token: 0x040084AB RID: 33963
	[JsonProperty("count")]
	public int count;

	// Token: 0x040084AC RID: 33964
	[JsonProperty("continuous")]
	public bool continuous;

	// Token: 0x040084AD RID: 33965
	[JsonProperty("productionLimitCount")]
	public int productionLimitCount;

	// Token: 0x040084AE RID: 33966
	[JsonProperty("isCodeProduction")]
	public bool isCodeProduction;

	// Token: 0x040084AF RID: 33967
	public int areaType;

	// Token: 0x040084B0 RID: 33968
	public float productionTime;

	// Token: 0x040084B1 RID: 33969
	public bool needFuelForAllProductionTime;

	// Token: 0x040084B2 RID: 33970
	public bool locked;

	// Token: 0x040084B3 RID: 33971
	public int Level;

	// Token: 0x040084B4 RID: 33972
	public Requirement[] requirements;

	// Token: 0x02002DAE RID: 11694
	[CompilerGenerated]
	[Serializable]
	public class Class1952
	{
		// Token: 0x06013471 RID: 78961 RVA: 0x00249622 File Offset: 0x00247822
		public int method_0(Requirement x, Requirement y)
		{
			if (!(x is ToolRequirement))
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x0400FEA8 RID: 65192
		public static readonly ProductionBuildAbstractClass.Class1952 class1952_0 = new ProductionBuildAbstractClass.Class1952();

		// Token: 0x0400FEA9 RID: 65193
		public static Comparison<Requirement> comparison_0;
	}
}
