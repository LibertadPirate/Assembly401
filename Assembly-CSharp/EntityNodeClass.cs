using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using UnityEngine;

// Token: 0x02001B53 RID: 6995
public class EntityNodeClass : GInterface448<EntityNodeClass>, IEnumerable<EntityNodeClass>, IEnumerable, ICloneable
{
	// Token: 0x14000384 RID: 900
	// (add) Token: 0x0600D42F RID: 54319 RVA: 0x00570AE0 File Offset: 0x0056ECE0
	// (remove) Token: 0x0600D430 RID: 54320 RVA: 0x00570B18 File Offset: 0x0056ED18
	public event Action<EntityNodeClass> OnCountUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<EntityNodeClass> action = this.action_0;
			Action<EntityNodeClass> action2;
			do
			{
				action2 = action;
				Action<EntityNodeClass> value2 = (Action<EntityNodeClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EntityNodeClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EntityNodeClass> action = this.action_0;
			Action<EntityNodeClass> action2;
			do
			{
				action2 = action;
				Action<EntityNodeClass> value2 = (Action<EntityNodeClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EntityNodeClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000385 RID: 901
	// (add) Token: 0x0600D431 RID: 54321 RVA: 0x00570B50 File Offset: 0x0056ED50
	// (remove) Token: 0x0600D432 RID: 54322 RVA: 0x00570B88 File Offset: 0x0056ED88
	public event Action<bool> OnNewStatusUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002449 RID: 9289
	// (get) Token: 0x0600D433 RID: 54323 RVA: 0x002046BB File Offset: 0x002028BB
	// (set) Token: 0x0600D434 RID: 54324 RVA: 0x002046C3 File Offset: 0x002028C3
	public EntityNodeClass Parent { get; set; }

	// Token: 0x1700244A RID: 9290
	// (get) Token: 0x0600D435 RID: 54325 RVA: 0x002046CC File Offset: 0x002028CC
	public string Id
	{
		get
		{
			return this.Data.Id;
		}
	}

	// Token: 0x1700244B RID: 9291
	// (get) Token: 0x0600D436 RID: 54326 RVA: 0x002046D9 File Offset: 0x002028D9
	public Dictionary<string, EntityNodeClass>.ValueCollection OriginalChildren
	{
		get
		{
			return this.OriginalChildrenDict.Values;
		}
	}

	// Token: 0x1700244C RID: 9292
	// (get) Token: 0x0600D437 RID: 54327 RVA: 0x002046E6 File Offset: 0x002028E6
	public Dictionary<string, EntityNodeClass>.ValueCollection Children
	{
		get
		{
			return this.ChildrenDict.Values;
		}
	}

	// Token: 0x1700244D RID: 9293
	// (get) Token: 0x0600D438 RID: 54328 RVA: 0x002046F3 File Offset: 0x002028F3
	// (set) Token: 0x0600D439 RID: 54329 RVA: 0x002046FB File Offset: 0x002028FB
	public bool New
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			Action<bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(value);
		}
	}

	// Token: 0x0600D43A RID: 54330 RVA: 0x00204715 File Offset: 0x00202915
	public IEnumerator<EntityNodeClass> GetEnumerator()
	{
		return this.ChildrenDict.Values.GetEnumerator();
	}

	// Token: 0x0600D43B RID: 54331 RVA: 0x0020472C File Offset: 0x0020292C
	public IEnumerator GetEnumerator_1()
	{
		return this.ChildrenDict.Values.GetEnumerator();
	}

	// Token: 0x0600D43C RID: 54332 RVA: 0x00570BC0 File Offset: 0x0056EDC0
	public EntityNodeClass CreateDummy(bool keepChildren = false)
	{
		EntityNodeClass entityNodeClass = (EntityNodeClass)this.Clone();
		entityNodeClass.IsDummy = true;
		entityNodeClass.OriginalChildrenDict = this.ChildrenDict;
		entityNodeClass.OriginalDepth = this.Depth;
		entityNodeClass.Parent = (keepChildren ? this.Parent : null);
		entityNodeClass.ChildrenDict = (keepChildren ? this.ChildrenDict : new Dictionary<string, EntityNodeClass>());
		entityNodeClass.Depth = 0;
		return entityNodeClass;
	}

	// Token: 0x1700244E RID: 9294
	// (get) Token: 0x0600D43D RID: 54333 RVA: 0x00204743 File Offset: 0x00202943
	public Color BackgroundColor
	{
		get
		{
			EntityNodeClass parent = this.Parent;
			if (parent == null)
			{
				return Color.clear;
			}
			return parent.Data.BackgroundColor;
		}
	}

	// Token: 0x1700244F RID: 9295
	// (get) Token: 0x0600D43E RID: 54334 RVA: 0x00570C28 File Offset: 0x0056EE28
	public EntityNodeClass TopParent
	{
		get
		{
			int num = 1000;
			EntityNodeClass entityNodeClass = this;
			while (entityNodeClass.Parent != null && --num > 0)
			{
				entityNodeClass = entityNodeClass.Parent;
			}
			if (num <= 0)
			{
				Debug.LogError("Possible infinite loop");
			}
			return entityNodeClass;
		}
	}

	// Token: 0x17002450 RID: 9296
	// (get) Token: 0x0600D43F RID: 54335 RVA: 0x00570C68 File Offset: 0x0056EE68
	public Color32 TextColor
	{
		get
		{
			Color32 color = (this.Data.BackgroundColor != Color.clear) ? new Color32(225, 240, 250, byte.MaxValue) : this.Color32_0;
			if (this.Children.Count > 0 && !object.Equals(this.Children.First<EntityNodeClass>().Color32_0, color))
			{
				foreach (EntityNodeClass entityNodeClass in this.Children)
				{
					entityNodeClass.Color32_0 = color;
				}
				return this.Color32_0;
			}
			return this.Color32_0;
		}
	}

	// Token: 0x0600D440 RID: 54336 RVA: 0x00570D30 File Offset: 0x0056EF30
	public bool EmbeddedNodeContains(string id)
	{
		for (EntityNodeClass entityNodeClass = this; entityNodeClass != null; entityNodeClass = entityNodeClass.Parent)
		{
			if (entityNodeClass.Data.Id == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600D441 RID: 54337 RVA: 0x0020475F File Offset: 0x0020295F
	public void ChangeChildrenCount(int count, bool call = true)
	{
		this.Count += count;
		if (call)
		{
			this.CountUpdatedCall();
		}
		EntityNodeClass parent = this.Parent;
		if (parent == null)
		{
			return;
		}
		parent.ChangeChildrenCount(count, call);
	}

	// Token: 0x0600D442 RID: 54338 RVA: 0x0020478A File Offset: 0x0020298A
	public void SetChildrenCount(int count)
	{
		this.Count = count;
		this.CountUpdatedCall();
	}

	// Token: 0x0600D443 RID: 54339 RVA: 0x00204799 File Offset: 0x00202999
	public void CountUpdatedCall()
	{
		Action<EntityNodeClass> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600D444 RID: 54340 RVA: 0x002047AC File Offset: 0x002029AC
	public void SetViewedStatus()
	{
		this.New = false;
		this.Parent.UpdateViewedStatusRecursively();
	}

	// Token: 0x0600D445 RID: 54341 RVA: 0x00570D64 File Offset: 0x0056EF64
	public void UpdateViewedStatusRecursively()
	{
		this.New = this.ChildrenDict.Values.Any(new Func<EntityNodeClass, bool>(EntityNodeClass.Class2525.class2525_0.method_0));
		EntityNodeClass parent = this.Parent;
		if (parent == null)
		{
			return;
		}
		parent.UpdateViewedStatusRecursively();
	}

	// Token: 0x0600D446 RID: 54342 RVA: 0x002047C0 File Offset: 0x002029C0
	public void AddNodeInitial(EntityNodeClass node)
	{
		this.ChildrenDict.Add(node.Id, node);
	}

	// Token: 0x0600D447 RID: 54343 RVA: 0x002047D4 File Offset: 0x002029D4
	public void InsertChildren(EntityNodeClass node)
	{
		if (this.ChildrenDict.ContainsKey(node.Id))
		{
			return;
		}
		this.ChildrenDict.Add(node.Id, node);
		this.UpdateViewedStatusRecursively();
		this.ChangeChildrenCount(1, true);
	}

	// Token: 0x0600D448 RID: 54344 RVA: 0x0020480A File Offset: 0x00202A0A
	public bool RemoveChildren(EntityNodeClass node)
	{
		bool flag = this.ChildrenDict.Remove(node.Id);
		if (flag)
		{
			this.UpdateViewedStatusRecursively();
			this.ChangeChildrenCount(-1, true);
		}
		return flag;
	}

	// Token: 0x0600D449 RID: 54345 RVA: 0x0020482E File Offset: 0x00202A2E
	public void ReplaceChildren(EntityNodeClass node)
	{
		this.RemoveChildren(node);
		this.ChildrenDict.Add(node.Id, node);
		this.UpdateViewedStatusRecursively();
		this.ChangeChildrenCount(1, true);
	}

	// Token: 0x0600D44A RID: 54346 RVA: 0x00204858 File Offset: 0x00202A58
	public bool TryGetChildById(string id, out EntityNodeClass child)
	{
		return this.ChildrenDict.TryGetValue(id, out child);
	}

	// Token: 0x0600D44B RID: 54347 RVA: 0x00570DB8 File Offset: 0x0056EFB8
	public string method_0()
	{
		if (!(this.Data.Item is Mod))
		{
			return this.method_2();
		}
		if (!(this.Data.BackgroundColor != Color.clear))
		{
			return this.method_1();
		}
		return this.Data.Icon;
	}

	// Token: 0x0600D44C RID: 54348 RVA: 0x00570E08 File Offset: 0x0056F008
	public string method_1()
	{
		if (this.Data.BackgroundColor != Color.clear && !string.IsNullOrEmpty(this.Data.Icon) && this.Data.Icon != "/files/handbook/")
		{
			return this.Data.Icon;
		}
		if (this.Parent == null)
		{
			return string.Empty;
		}
		string icon = this.Parent.Data.Icon;
		if (this.Data.BackgroundColor != Color.clear && !string.IsNullOrEmpty(icon) && icon != "/files/handbook/")
		{
			return icon;
		}
		return this.Parent.method_1();
	}

	// Token: 0x0600D44D RID: 54349 RVA: 0x00570EBC File Offset: 0x0056F0BC
	public string method_2()
	{
		if (!string.IsNullOrEmpty(this.Data.Icon) && this.Data.Icon != "/files/handbook/")
		{
			return this.Data.Icon;
		}
		if (this.Parent == null)
		{
			return string.Empty;
		}
		string icon = this.Parent.Data.Icon;
		if (!string.IsNullOrEmpty(icon) && icon != "/files/handbook/")
		{
			return icon;
		}
		return this.Parent.method_2();
	}

	// Token: 0x0600D44E RID: 54350 RVA: 0x00570F40 File Offset: 0x0056F140
	public void CacheParentsAndDepth()
	{
		foreach (EntityNodeClass entityNodeClass in this.Children)
		{
			entityNodeClass.Parent = this;
			entityNodeClass.CacheParentsAndDepth();
		}
		string[] category = this.GetCategory("");
		this.Category = category;
		this.Depth = category.Length;
	}

	// Token: 0x0600D44F RID: 54351 RVA: 0x00570FB4 File Offset: 0x0056F1B4
	public bool CanShowNodeView(EViewListType viewListType)
	{
		bool flag = this.Count > 0;
		if (viewListType == EViewListType.WeaponBuild)
		{
			return flag;
		}
		return flag || (viewListType.IsDisplayChildCount() && this.Data.Type == ENodeType.Item);
	}

	// Token: 0x0600D450 RID: 54352 RVA: 0x00570FF0 File Offset: 0x0056F1F0
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"Id: ",
			this.Data.Id,
			", name: ",
			this.Data.Name.Localized(null),
			", count: ",
			this.Count.ToString()
		});
	}

	// Token: 0x0600D451 RID: 54353 RVA: 0x00571050 File Offset: 0x0056F250
	public object Clone()
	{
		HandbookData handbookData = this.Data.Clone();
		handbookData.Icon = this.method_0();
		return new EntityNodeClass
		{
			Parent = this.Parent,
			ChildrenDict = this.ChildrenDict,
			Count = this.Count,
			New = this.New,
			Depth = this.Depth,
			Data = handbookData,
			Category = this.Category
		};
	}

	// Token: 0x0400A3CF RID: 41935
	[CompilerGenerated]
	private Action<EntityNodeClass> action_0;

	// Token: 0x0400A3D0 RID: 41936
	[CompilerGenerated]
	private Action<bool> action_1;

	// Token: 0x0400A3D1 RID: 41937
	[CompilerGenerated]
	[NonSerialized]
	public EntityNodeClass EntityNodeClass;

	// Token: 0x0400A3D2 RID: 41938
	public bool IsDummy;

	// Token: 0x0400A3D3 RID: 41939
	public int OriginalDepth;

	// Token: 0x0400A3D4 RID: 41940
	public Dictionary<string, EntityNodeClass> OriginalChildrenDict = new Dictionary<string, EntityNodeClass>();

	// Token: 0x0400A3D5 RID: 41941
	public int Depth;

	// Token: 0x0400A3D6 RID: 41942
	public Dictionary<string, EntityNodeClass> ChildrenDict = new Dictionary<string, EntityNodeClass>();

	// Token: 0x0400A3D7 RID: 41943
	public int Count;

	// Token: 0x0400A3D8 RID: 41944
	public HandbookData Data;

	// Token: 0x0400A3D9 RID: 41945
	public string[] Category = Array.Empty<string>();

	// Token: 0x0400A3DA RID: 41946
	[NonSerialized]
	public Color32 Color32_0 = new Color32(197, 195, 178, byte.MaxValue);

	// Token: 0x0400A3DB RID: 41947
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0200324C RID: 12876
	[CompilerGenerated]
	[Serializable]
	public class Class2525
	{
		// Token: 0x0601441C RID: 82972 RVA: 0x00254601 File Offset: 0x00252801
		public bool method_0(EntityNodeClass x)
		{
			return x.New;
		}

		// Token: 0x04010E87 RID: 69255
		public static readonly EntityNodeClass.Class2525 class2525_0 = new EntityNodeClass.Class2525();

		// Token: 0x04010E88 RID: 69256
		public static Func<EntityNodeClass, bool> func_0;
	}
}
