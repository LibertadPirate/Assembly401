using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

// Token: 0x02001A79 RID: 6777
public class TraderControllerClass : IItemOwner, EFT.InventoryLogic.IContainer, IItemContainer, IIdGenerator
{
	// Token: 0x14000370 RID: 880
	// (add) Token: 0x0600CE84 RID: 52868 RVA: 0x00561308 File Offset: 0x0055F508
	// (remove) Token: 0x0600CE85 RID: 52869 RVA: 0x00561340 File Offset: 0x0055F540
	public event Action<GEventArgs2> AddItemEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs2> action = this.action_0;
			Action<GEventArgs2> action2;
			do
			{
				action2 = action;
				Action<GEventArgs2> value2 = (Action<GEventArgs2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs2>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs2> action = this.action_0;
			Action<GEventArgs2> action2;
			do
			{
				action2 = action;
				Action<GEventArgs2> value2 = (Action<GEventArgs2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs2>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700231F RID: 8991
	// (get) Token: 0x0600CE86 RID: 52870 RVA: 0x00200001 File Offset: 0x001FE201
	public virtual bool InboundTransfer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002320 RID: 8992
	// (get) Token: 0x0600CE87 RID: 52871 RVA: 0x00200004 File Offset: 0x001FE204
	[CanBeNull]
	public StashGridClass[] MainStorage
	{
		get
		{
			CompoundItem root = this.Root;
			if (root == null)
			{
				return null;
			}
			return root.Grids;
		}
	}

	// Token: 0x17002321 RID: 8993
	// (get) Token: 0x0600CE88 RID: 52872 RVA: 0x00200017 File Offset: 0x001FE217
	[CanBeNull]
	public virtual CompoundItem Root
	{
		get
		{
			return this.RootItem as CompoundItem;
		}
	}

	// Token: 0x17002322 RID: 8994
	// (get) Token: 0x0600CE89 RID: 52873 RVA: 0x00200024 File Offset: 0x001FE224
	public virtual ISearchController SearchController { get; }

	// Token: 0x0600CE8A RID: 52874 RVA: 0x00561378 File Offset: 0x0055F578
	public void method_0(GEventArgs2 obj)
	{
		try
		{
			Action<GEventArgs2> action = this.action_0;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000371 RID: 881
	// (add) Token: 0x0600CE8B RID: 52875 RVA: 0x005613B0 File Offset: 0x0055F5B0
	// (remove) Token: 0x0600CE8C RID: 52876 RVA: 0x005613E8 File Offset: 0x0055F5E8
	public event Action<GEventArgs3> RemoveItemEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs3> action = this.action_1;
			Action<GEventArgs3> action2;
			do
			{
				action2 = action;
				Action<GEventArgs3> value2 = (Action<GEventArgs3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs3>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs3> action = this.action_1;
			Action<GEventArgs3> action2;
			do
			{
				action2 = action;
				Action<GEventArgs3> value2 = (Action<GEventArgs3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs3>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE8D RID: 52877 RVA: 0x00561420 File Offset: 0x0055F620
	public void method_1(GEventArgs3 obj)
	{
		try
		{
			Action<GEventArgs3> action = this.action_1;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000372 RID: 882
	// (add) Token: 0x0600CE8E RID: 52878 RVA: 0x00561458 File Offset: 0x0055F658
	// (remove) Token: 0x0600CE8F RID: 52879 RVA: 0x00561490 File Offset: 0x0055F690
	public event Action<GEventArgs6> ExamineEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs6> action = this.action_2;
			Action<GEventArgs6> action2;
			do
			{
				action2 = action;
				Action<GEventArgs6> value2 = (Action<GEventArgs6>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs6>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs6> action = this.action_2;
			Action<GEventArgs6> action2;
			do
			{
				action2 = action;
				Action<GEventArgs6> value2 = (Action<GEventArgs6>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs6>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE90 RID: 52880 RVA: 0x005614C8 File Offset: 0x0055F6C8
	public void method_2(GEventArgs6 obj)
	{
		try
		{
			Action<GEventArgs6> action = this.action_2;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000373 RID: 883
	// (add) Token: 0x0600CE91 RID: 52881 RVA: 0x00561500 File Offset: 0x0055F700
	// (remove) Token: 0x0600CE92 RID: 52882 RVA: 0x00561538 File Offset: 0x0055F738
	public event Action<GEventArgs6> PlayerExamineEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs6> action = this.action_3;
			Action<GEventArgs6> action2;
			do
			{
				action2 = action;
				Action<GEventArgs6> value2 = (Action<GEventArgs6>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs6>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs6> action = this.action_3;
			Action<GEventArgs6> action2;
			do
			{
				action2 = action;
				Action<GEventArgs6> value2 = (Action<GEventArgs6>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs6>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE93 RID: 52883 RVA: 0x00561570 File Offset: 0x0055F770
	public void method_3(GEventArgs6 obj)
	{
		try
		{
			Action<GEventArgs6> action = this.action_3;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000374 RID: 884
	// (add) Token: 0x0600CE94 RID: 52884 RVA: 0x005615A8 File Offset: 0x0055F7A8
	// (remove) Token: 0x0600CE95 RID: 52885 RVA: 0x005615E0 File Offset: 0x0055F7E0
	public event Action<Weapon> OnChamberCheck
	{
		[CompilerGenerated]
		add
		{
			Action<Weapon> action = this.action_4;
			Action<Weapon> action2;
			do
			{
				action2 = action;
				Action<Weapon> value2 = (Action<Weapon>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Weapon> action = this.action_4;
			Action<Weapon> action2;
			do
			{
				action2 = action;
				Action<Weapon> value2 = (Action<Weapon>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE96 RID: 52886 RVA: 0x00561618 File Offset: 0x0055F818
	public void method_4(Weapon obj)
	{
		try
		{
			Action<Weapon> action = this.action_4;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000375 RID: 885
	// (add) Token: 0x0600CE97 RID: 52887 RVA: 0x00561650 File Offset: 0x0055F850
	// (remove) Token: 0x0600CE98 RID: 52888 RVA: 0x00561688 File Offset: 0x0055F888
	public event Action<GEventArgs14> CreateMapMarkerEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs14> action = this.action_5;
			Action<GEventArgs14> action2;
			do
			{
				action2 = action;
				Action<GEventArgs14> value2 = (Action<GEventArgs14>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs14>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs14> action = this.action_5;
			Action<GEventArgs14> action2;
			do
			{
				action2 = action;
				Action<GEventArgs14> value2 = (Action<GEventArgs14>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs14>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE99 RID: 52889 RVA: 0x005616C0 File Offset: 0x0055F8C0
	public void method_5(GEventArgs14 obj)
	{
		try
		{
			Action<GEventArgs14> action = this.action_5;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000376 RID: 886
	// (add) Token: 0x0600CE9A RID: 52890 RVA: 0x005616F8 File Offset: 0x0055F8F8
	// (remove) Token: 0x0600CE9B RID: 52891 RVA: 0x00561730 File Offset: 0x0055F930
	public event Action<GEventArgs15> EditMapMarkerEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs15> action = this.action_6;
			Action<GEventArgs15> action2;
			do
			{
				action2 = action;
				Action<GEventArgs15> value2 = (Action<GEventArgs15>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs15>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs15> action = this.action_6;
			Action<GEventArgs15> action2;
			do
			{
				action2 = action;
				Action<GEventArgs15> value2 = (Action<GEventArgs15>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs15>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE9C RID: 52892 RVA: 0x00561768 File Offset: 0x0055F968
	public void method_6(GEventArgs15 obj)
	{
		try
		{
			Action<GEventArgs15> action = this.action_6;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000377 RID: 887
	// (add) Token: 0x0600CE9D RID: 52893 RVA: 0x005617A0 File Offset: 0x0055F9A0
	// (remove) Token: 0x0600CE9E RID: 52894 RVA: 0x005617D8 File Offset: 0x0055F9D8
	public event Action<GEventArgs16> DeleteMapMarkerEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs16> action = this.action_7;
			Action<GEventArgs16> action2;
			do
			{
				action2 = action;
				Action<GEventArgs16> value2 = (Action<GEventArgs16>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs16>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs16> action = this.action_7;
			Action<GEventArgs16> action2;
			do
			{
				action2 = action;
				Action<GEventArgs16> value2 = (Action<GEventArgs16>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs16>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CE9F RID: 52895 RVA: 0x00561810 File Offset: 0x0055FA10
	public void method_7(GEventArgs16 obj)
	{
		try
		{
			Action<GEventArgs16> action = this.action_7;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000378 RID: 888
	// (add) Token: 0x0600CEA0 RID: 52896 RVA: 0x00561848 File Offset: 0x0055FA48
	// (remove) Token: 0x0600CEA1 RID: 52897 RVA: 0x00561880 File Offset: 0x0055FA80
	public event Action<GEventArgs18> RefreshItemEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs18> action = this.action_8;
			Action<GEventArgs18> action2;
			do
			{
				action2 = action;
				Action<GEventArgs18> value2 = (Action<GEventArgs18>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs18>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs18> action = this.action_8;
			Action<GEventArgs18> action2;
			do
			{
				action2 = action;
				Action<GEventArgs18> value2 = (Action<GEventArgs18>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs18>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CEA2 RID: 52898 RVA: 0x005618B8 File Offset: 0x0055FAB8
	public void method_8(GEventArgs18 obj)
	{
		try
		{
			Action<GEventArgs18> action = this.action_8;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x14000379 RID: 889
	// (add) Token: 0x0600CEA3 RID: 52899 RVA: 0x005618F0 File Offset: 0x0055FAF0
	// (remove) Token: 0x0600CEA4 RID: 52900 RVA: 0x00561928 File Offset: 0x0055FB28
	public event Action<GEventArgs1> ActiveEventAdded
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs1> action = this.action_9;
			Action<GEventArgs1> action2;
			do
			{
				action2 = action;
				Action<GEventArgs1> value2 = (Action<GEventArgs1>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs1>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs1> action = this.action_9;
			Action<GEventArgs1> action2;
			do
			{
				action2 = action;
				Action<GEventArgs1> value2 = (Action<GEventArgs1>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs1>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CEA5 RID: 52901 RVA: 0x00561960 File Offset: 0x0055FB60
	public void method_9(GEventArgs1 obj)
	{
		try
		{
			Action<GEventArgs1> action = this.action_9;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x1400037A RID: 890
	// (add) Token: 0x0600CEA6 RID: 52902 RVA: 0x00561998 File Offset: 0x0055FB98
	// (remove) Token: 0x0600CEA7 RID: 52903 RVA: 0x005619D0 File Offset: 0x0055FBD0
	public event Action<GEventArgs1> ActiveEventsChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GEventArgs1> action = this.action_10;
			Action<GEventArgs1> action2;
			do
			{
				action2 = action;
				Action<GEventArgs1> value2 = (Action<GEventArgs1>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs1>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GEventArgs1> action = this.action_10;
			Action<GEventArgs1> action2;
			do
			{
				action2 = action;
				Action<GEventArgs1> value2 = (Action<GEventArgs1>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GEventArgs1>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CEA8 RID: 52904 RVA: 0x00561A08 File Offset: 0x0055FC08
	public void method_10(GEventArgs1 obj)
	{
		try
		{
			Action<GEventArgs1> action = this.action_10;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x1400037B RID: 891
	// (add) Token: 0x0600CEA9 RID: 52905 RVA: 0x00561A40 File Offset: 0x0055FC40
	// (remove) Token: 0x0600CEAA RID: 52906 RVA: 0x00561A78 File Offset: 0x0055FC78
	public event Action<bool> OnLockedStatusChange
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_11;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_11;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600CEAB RID: 52907 RVA: 0x00561AB0 File Offset: 0x0055FCB0
	public void method_11(bool obj)
	{
		try
		{
			Action<bool> action = this.action_11;
			if (action != null)
			{
				action(obj);
			}
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	// Token: 0x17002323 RID: 8995
	// (get) Token: 0x0600CEAC RID: 52908 RVA: 0x0020002C File Offset: 0x001FE22C
	public MongoID CurrentId
	{
		get
		{
			return this.MongoID_0;
		}
	}

	// Token: 0x17002324 RID: 8996
	// (get) Token: 0x0600CEAD RID: 52909 RVA: 0x00200034 File Offset: 0x001FE234
	public ushort NextOperationId
	{
		get
		{
			return this.Ushort_0;
		}
	}

	// Token: 0x17002325 RID: 8997
	// (get) Token: 0x0600CEAE RID: 52910 RVA: 0x0020003C File Offset: 0x001FE23C
	public MongoID NextId
	{
		get
		{
			return this.NextId;
		}
	}

	// Token: 0x17002326 RID: 8998
	// (get) Token: 0x0600CEAF RID: 52911 RVA: 0x00561AE8 File Offset: 0x0055FCE8
	public virtual MongoID NextId
	{
		get
		{
			MongoID mongoID_ = this.MongoID_0;
			this.MongoID_0 = ++mongoID_;
			return mongoID_;
		}
	}

	// Token: 0x0600CEB0 RID: 52912 RVA: 0x00200044 File Offset: 0x001FE244
	public ushort method_12()
	{
		ushort ushort_ = this.Ushort_0;
		this.Ushort_0 += 1;
		return ushort_;
	}

	// Token: 0x0600CEB1 RID: 52913 RVA: 0x00561B0C File Offset: 0x0055FD0C
	public void method_13(BaseDescriptorClass descriptor)
	{
		ushort operationId = descriptor.OperationId;
		if (operationId <= this.Ushort_0 && this.Ushort_0 - operationId <= 32767)
		{
			ushort ushort_ = this.Ushort_0 + 1;
			this.Ushort_0 = ushort_;
			this.Ushort_0 = ushort_;
			return;
		}
	}

	// Token: 0x0600CEB2 RID: 52914 RVA: 0x0020005B File Offset: 0x001FE25B
	public void RollBack_1()
	{
		this.RollBack();
	}

	// Token: 0x0600CEB3 RID: 52915 RVA: 0x00200063 File Offset: 0x001FE263
	public virtual void RollBack()
	{
		this.MongoID_0 = --this.MongoID_0;
	}

	// Token: 0x17002327 RID: 8999
	// (get) Token: 0x0600CEB4 RID: 52916 RVA: 0x00200076 File Offset: 0x001FE276
	public string ID { get; }

	// Token: 0x17002328 RID: 9000
	// (get) Token: 0x0600CEB5 RID: 52917 RVA: 0x0020007E File Offset: 0x001FE27E
	public ItemFilter[] Filters { get; }

	// Token: 0x17002329 RID: 9001
	// (get) Token: 0x0600CEB6 RID: 52918 RVA: 0x00200086 File Offset: 0x001FE286
	public Item ParentItem
	{
		get
		{
			return this.RootItem;
		}
	}

	// Token: 0x1700232A RID: 9002
	// (get) Token: 0x0600CEB7 RID: 52919 RVA: 0x0020008E File Offset: 0x001FE28E
	public Item RootItem { get; }

	// Token: 0x1700232B RID: 9003
	// (get) Token: 0x0600CEB8 RID: 52920 RVA: 0x00200096 File Offset: 0x001FE296
	public EParentMergeType MergeContainerWithChildren
	{
		get
		{
			return EParentMergeType.InheritFromItem;
		}
	}

	// Token: 0x1700232C RID: 9004
	// (get) Token: 0x0600CEB9 RID: 52921 RVA: 0x00200099 File Offset: 0x001FE299
	public string Name { get; }

	// Token: 0x1700232D RID: 9005
	// (get) Token: 0x0600CEBA RID: 52922 RVA: 0x002000A1 File Offset: 0x001FE2A1
	public string ContainerName
	{
		get
		{
			return (this.Boolean_0 ? this.Name.Localized(null) : this.Name).ToUpper();
		}
	}

	// Token: 0x1700232E RID: 9006
	// (get) Token: 0x0600CEBB RID: 52923 RVA: 0x002000C4 File Offset: 0x001FE2C4
	public bool Boolean_0 { get; }

	// Token: 0x1700232F RID: 9007
	// (get) Token: 0x0600CEBC RID: 52924 RVA: 0x002000CC File Offset: 0x001FE2CC
	public EOwnerType OwnerType { get; }

	// Token: 0x17002330 RID: 9008
	// (get) Token: 0x0600CEBD RID: 52925 RVA: 0x002000D4 File Offset: 0x001FE2D4
	// (set) Token: 0x0600CEBE RID: 52926 RVA: 0x002000DC File Offset: 0x001FE2DC
	public virtual bool Locked
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
			this.method_11(this.Bool_0);
		}
	}

	// Token: 0x17002331 RID: 9009
	// (get) Token: 0x0600CEBF RID: 52927 RVA: 0x002000F1 File Offset: 0x001FE2F1
	public List<GEventArgs1> List_0 { get; } = new List<GEventArgs1>();

	// Token: 0x17002332 RID: 9010
	// (get) Token: 0x0600CEC0 RID: 52928 RVA: 0x002000F9 File Offset: 0x001FE2F9
	public bool HasActiveEvents
	{
		get
		{
			return this.List_0.Count > 0;
		}
	}

	// Token: 0x17002333 RID: 9011
	// (get) Token: 0x0600CEC1 RID: 52929 RVA: 0x00200109 File Offset: 0x001FE309
	public bool IsChangingWeapon
	{
		get
		{
			return this.List_0.Any(new Func<GEventArgs1, bool>(TraderControllerClass.Class2444.class2444_0.method_0));
		}
	}

	// Token: 0x17002334 RID: 9012
	// (get) Token: 0x0600CEC2 RID: 52930 RVA: 0x00200135 File Offset: 0x001FE335
	public IEnumerable<Item> Items
	{
		get
		{
			TraderControllerClass.Class2454 @class = new TraderControllerClass.Class2454(-2);
			@class.TraderControllerClass = this;
			return @class;
		}
	}

	// Token: 0x0600CEC3 RID: 52931 RVA: 0x00561B54 File Offset: 0x0055FD54
	public TraderControllerClass(Item rootItem, string profileId, string name, bool canBeLocalized = true, EOwnerType type = EOwnerType.Profile)
	{
		this.RootItem = rootItem;
		this.ID = profileId;
		this.Name = name;
		this.Boolean_0 = canBeLocalized;
		this.OwnerType = type;
		if (this.RootItem.CurrentAddress == null)
		{
			this.RootItem.CurrentAddress = this.CreateItemAddress();
		}
		this.SearchController = GClass2240.Instance;
		this.Logger = new TraderControllerClass.GClass3389(this);
	}

	// Token: 0x0600CEC4 RID: 52932 RVA: 0x00200145 File Offset: 0x001FE345
	public string method_14()
	{
		return string.Format("{0}|{1}|{2}", this.ID, this.Name, this.OwnerType);
	}

	// Token: 0x0600CEC5 RID: 52933 RVA: 0x00200168 File Offset: 0x001FE368
	public int GetHashSum()
	{
		return this.RootItem.GetHashSum() + this.ID.GetHashCode();
	}

	// Token: 0x0600CEC6 RID: 52934 RVA: 0x00200181 File Offset: 0x001FE381
	public void UpdateLockedStatus()
	{
		this.method_11(this.Locked);
	}

	// Token: 0x0600CEC7 RID: 52935 RVA: 0x0020018F File Offset: 0x001FE38F
	public void RegisterView(GInterface179 view)
	{
		this.HashSet_0.Add(view);
	}

	// Token: 0x0600CEC8 RID: 52936 RVA: 0x0020019E File Offset: 0x001FE39E
	public void UnregisterView(GInterface179 view)
	{
		this.HashSet_0.Remove(view);
	}

	// Token: 0x0600CEC9 RID: 52937 RVA: 0x00561C00 File Offset: 0x0055FE00
	public IEnumerable<T> SelectEvents<T>(Item item = null) where T : GEventArgs1
	{
		TraderControllerClass.Class2445<T> @class = new TraderControllerClass.Class2445<T>();
		@class.item = item;
		return this.List_0.OfType<T>().Where(new Func<T, bool>(@class.method_0));
	}

	// Token: 0x0600CECA RID: 52938 RVA: 0x00561C38 File Offset: 0x0055FE38
	public IEnumerable<GEventArgs1> SelectEvents(Item item)
	{
		TraderControllerClass.Class2446 @class = new TraderControllerClass.Class2446();
		@class.item = item;
		if (@class.item != null)
		{
			return this.List_0.Where(new Func<GEventArgs1, bool>(@class.method_0));
		}
		return this.List_0.ToList<GEventArgs1>();
	}

	// Token: 0x0600CECB RID: 52939 RVA: 0x002001AD File Offset: 0x001FE3AD
	public void RemoveActiveEvent(GEventArgs1 activeEvent)
	{
		this.List_0.Remove(activeEvent);
		this.RaiseEvent(new GEventArgs18(activeEvent.Item, this, false, false));
		this.method_10(activeEvent);
	}

	// Token: 0x0600CECC RID: 52940 RVA: 0x002001D7 File Offset: 0x001FE3D7
	public void method_15(GEventArgs1 activeEvent)
	{
		this.List_0.Add(activeEvent);
		this.method_9(activeEvent);
		this.method_10(activeEvent);
	}

	// Token: 0x0600CECD RID: 52941 RVA: 0x00561C80 File Offset: 0x0055FE80
	public virtual GStruct155 CheckItemAction(Item item, ItemAddress location)
	{
		if (item.CurrentAddress == null)
		{
			GStruct155 result = default(GStruct155);
			return result;
		}
		LockableComponent itemComponent;
		if (!item.CheckForLockable(out itemComponent))
		{
			return new InteractionsHandlerClass.GClass1593(itemComponent);
		}
		if (location != null && !location.Container.ParentItem.CheckForLockable(out itemComponent))
		{
			return new InteractionsHandlerClass.GClass1593(itemComponent);
		}
		bool flag = false;
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem != null)
		{
			foreach (Item item2 in compoundItem.GetAllItems())
			{
				foreach (GEventArgs1 geventArgs in this.List_0)
				{
					if (item2 == geventArgs.Item)
					{
						flag = true;
					}
					if (geventArgs.Location != null && geventArgs.Location.Container.ParentItem == item2)
					{
						flag = true;
					}
					if (location != null && geventArgs.Location != null && TraderControllerClass.smethod_0(item2, location, geventArgs.Item, geventArgs.Location))
					{
						flag = true;
					}
					if (flag)
					{
						return new GClass1561(item, this.ParentItem.GetRootItem());
					}
				}
			}
		}
		foreach (GEventArgs1 geventArgs2 in this.List_0)
		{
			TraderControllerClass.Class2447 @class = new TraderControllerClass.Class2447();
			GEventArgs7 geventArgs3 = geventArgs2 as GEventArgs7;
			if (geventArgs3 != null && (geventArgs3.TargetItem == item || geventArgs3.Item == item))
			{
				flag = true;
			}
			GEventArgs8 geventArgs4 = geventArgs2 as GEventArgs8;
			if (geventArgs4 != null && (geventArgs4.FromItem == item || geventArgs4.Item == item || geventArgs4.TargetItem == item))
			{
				flag = true;
			}
			GEventArgs2 geventArgs5 = geventArgs2 as GEventArgs2;
			if (geventArgs5 != null && item == geventArgs5.To.Container.ParentItem)
			{
				flag = true;
			}
			GEventArgs3 geventArgs6 = geventArgs2 as GEventArgs3;
			if (geventArgs6 != null)
			{
				if (item.Parent.Container.ParentItem == geventArgs6.Item)
				{
					flag = true;
				}
				if (object.Equals(geventArgs6.From, location))
				{
					flag = true;
				}
			}
			@class.inOutHandsProcess = (geventArgs2 as GEventArgs17);
			if (@class.inOutHandsProcess != null)
			{
				if (item.GetAllParentItemsAndSelf(false).Any(new Func<Item, bool>(@class.method_0)))
				{
					flag = true;
				}
				if (location != null && location.Container.ParentItem.GetAllParentItemsAndSelf(false).Any(new Func<Item, bool>(@class.method_1)))
				{
					flag = true;
				}
			}
			if (item == geventArgs2.Item)
			{
				flag = true;
			}
			if (location != null && geventArgs2.Location != null && TraderControllerClass.smethod_0(item, location, geventArgs2.Item, geventArgs2.Location))
			{
				flag = true;
			}
			if (flag)
			{
				return new GClass1561(item, this.ParentItem.GetRootItem());
			}
		}
		if (!this.method_16(item, location))
		{
			return default(GStruct155);
		}
		return new GClass1568(item, location);
	}

	// Token: 0x0600CECE RID: 52942 RVA: 0x00561FC8 File Offset: 0x005601C8
	public bool HasForeignEvents(Item item, TraderControllerClass anotherOwner)
	{
		if (this == anotherOwner)
		{
			return false;
		}
		this.List_2.Clear();
		item.GetAllItemsNonAlloc(this.List_2, false, true);
		foreach (Item item2 in this.List_2)
		{
			foreach (GEventArgs1 geventArgs in this.List_0)
			{
				ItemAddress location = geventArgs.Location;
				if (!geventArgs.OwnerId.Equals(anotherOwner.ID))
				{
					if (item2 == geventArgs.Item)
					{
						return true;
					}
					if (location != null && location.Container.ParentItem == item2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600CECF RID: 52943 RVA: 0x005620BC File Offset: 0x005602BC
	public bool method_16(Item item, ItemAddress location)
	{
		if (item.IsSpecialSlotOnly)
		{
			return this.method_18(item, location);
		}
		CompoundItem compoundItem = item as CompoundItem;
		return compoundItem != null && this.method_17(compoundItem, location);
	}

	// Token: 0x0600CED0 RID: 52944 RVA: 0x005620F0 File Offset: 0x005602F0
	public bool method_17(CompoundItem compoundItem, ItemAddress location)
	{
		foreach (EFT.InventoryLogic.IContainer container in compoundItem.Containers)
		{
			foreach (Item item in container.Items)
			{
				if (item.IsSpecialSlotOnly)
				{
					return this.method_18(item, location);
				}
				CompoundItem compoundItem2 = item as CompoundItem;
				if (compoundItem2 != null && this.method_17(compoundItem2, location))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600CED1 RID: 52945 RVA: 0x002001F3 File Offset: 0x001FE3F3
	public bool method_18(Item item, ItemAddress location)
	{
		if (location == null)
		{
			return false;
		}
		if (item.IsSpecialSlotOnly)
		{
			if (this.OwnerType == EOwnerType.Mail || this.IsRootAddressIsStash(location))
			{
				return false;
			}
			if (!location.IsSpecialSlotAddress())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600CED2 RID: 52946 RVA: 0x00200221 File Offset: 0x001FE421
	public virtual bool IsRootAddressIsStash(ItemAddress location)
	{
		return false;
	}

	// Token: 0x0600CED3 RID: 52947 RVA: 0x0056219C File Offset: 0x0056039C
	public int GetStackMaxSizeFor(Item item)
	{
		int result;
		if (!this.IsLimitedAtAddress(item.TemplateId, item.CurrentAddress, out result))
		{
			return item.StackMaxSize;
		}
		return result;
	}

	// Token: 0x0600CED4 RID: 52948 RVA: 0x00200224 File Offset: 0x001FE424
	public Task<IResult> LoadMagazine(AmmoItemClass ammo, MagazineItemClass magazine, int loadCount)
	{
		return this.LoadMagazine(ammo, magazine, loadCount, false);
	}

	// Token: 0x0600CED5 RID: 52949 RVA: 0x005621CC File Offset: 0x005603CC
	public virtual Task<IResult> LoadMagazine(AmmoItemClass ammo, MagazineItemClass magazine, int loadCount, bool ignoreRestrictions)
	{
		if (Singleton<GUISounds>.Instantiated)
		{
			Singleton<GUISounds>.Instance.PlayUILoadSound();
		}
		GStruct153 operationResult = ignoreRestrictions ? magazine.ApplyWithoutRestrictions(this, ammo, int.MaxValue, true) : magazine.Apply(this, ammo, int.MaxValue, true);
		return this.TryRunNetworkTransaction(operationResult, null);
	}

	// Token: 0x0600CED6 RID: 52950 RVA: 0x00562218 File Offset: 0x00560418
	public virtual Task<IResult> LoadMultiBarrelWeapon(Weapon weapon, AmmoItemClass ammo, int ammoCount)
	{
		TraderControllerClass.Struct899 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TraderControllerClass = this;
		@struct.weapon = weapon;
		@struct.ammo = ammo;
		@struct.ammoCount = ammoCount;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderControllerClass.Struct899>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600CED7 RID: 52951 RVA: 0x00562274 File Offset: 0x00560474
	public virtual Task<IResult> LoadWeaponWithAmmo(Weapon weapon, AmmoItemClass ammo, int ammoCount)
	{
		TraderControllerClass.Struct900 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.TraderControllerClass = this;
		@struct.weapon = weapon;
		@struct.ammo = ammo;
		@struct.ammoCount = ammoCount;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderControllerClass.Struct900>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600CED8 RID: 52952 RVA: 0x00200230 File Offset: 0x001FE430
	public virtual void StopProcesses()
	{
	}

	// Token: 0x0600CED9 RID: 52953 RVA: 0x00200232 File Offset: 0x001FE432
	public virtual bool CheckedChamber(Weapon weapon)
	{
		return true;
	}

	// Token: 0x0600CEDA RID: 52954 RVA: 0x00200235 File Offset: 0x001FE435
	public virtual void CheckChamber(Weapon weapon, bool status)
	{
		this.method_4(weapon);
	}

	// Token: 0x0600CEDB RID: 52955 RVA: 0x0020023E File Offset: 0x001FE43E
	public bool HasAnyHandsAction()
	{
		return this.List_0.Any(new Func<GEventArgs1, bool>(TraderControllerClass.Class2444.class2444_0.method_1));
	}

	// Token: 0x0600CEDC RID: 52956 RVA: 0x0020026A File Offset: 0x001FE46A
	public bool HasUninterruptibleAction()
	{
		return this.List_0.Any(new Func<GEventArgs1, bool>(TraderControllerClass.Class2444.class2444_0.method_2));
	}

	// Token: 0x0600CEDD RID: 52957 RVA: 0x005622D0 File Offset: 0x005604D0
	public static bool smethod_0(Item item, ItemAddress location, Item eventItem, ItemAddress eventLocation)
	{
		GClass3393 gclass = location as GClass3393;
		if (gclass != null)
		{
			GClass3393 gclass2 = eventLocation as GClass3393;
			if (gclass2 != null)
			{
				if (location.Container == eventLocation.Container)
				{
					int x = gclass.LocationInGrid.x;
					int y = gclass.LocationInGrid.y;
					int x2 = gclass2.LocationInGrid.x;
					int y2 = gclass2.LocationInGrid.y;
					XYCellSizeStruct xycellSizeStruct = item.CalculateCellSize();
					XYCellSizeStruct xycellSizeStruct2 = eventItem.CalculateCellSize();
					int num = x + ((gclass.LocationInGrid.r == ItemRotation.Horizontal) ? xycellSizeStruct.X : xycellSizeStruct.Y);
					int num2 = y + ((gclass.LocationInGrid.r == ItemRotation.Horizontal) ? xycellSizeStruct.Y : xycellSizeStruct.X);
					int num3 = x2 + ((gclass2.LocationInGrid.r == ItemRotation.Horizontal) ? xycellSizeStruct2.X : xycellSizeStruct2.Y);
					int num4 = y2 + ((gclass2.LocationInGrid.r == ItemRotation.Horizontal) ? xycellSizeStruct2.Y : xycellSizeStruct2.X);
					return x < num3 && num > x2 && y < num4 && num2 > y2;
				}
				return false;
			}
		}
		if (location.Equals(eventLocation))
		{
			return true;
		}
		return false;
	}

	// Token: 0x0600CEDE RID: 52958 RVA: 0x005623F0 File Offset: 0x005605F0
	public virtual BaseInventoryOperationClass ConvertOperationResultToOperation(IRaiseEvents operationResult)
	{
		GClass3433 gclass = operationResult as GClass3433;
		if (gclass != null)
		{
			return new GClass3520(this.method_12(), this, gclass.QuestController, gclass.Quest);
		}
		if (operationResult is GStruct426<QuestClass>)
		{
			GStruct426<QuestClass> gstruct = (GStruct426<QuestClass>)operationResult;
			return new GClass3521(this.method_12(), this, (AbstractQuestControllerClass)gstruct.ConditionalController, gstruct.Conditional);
		}
		GClass3434 gclass2 = operationResult as GClass3434;
		if (gclass2 != null)
		{
			return new GClass3522(this.method_12(), gclass2.Quest, gclass2.Items, gclass2.Condition, this, gclass2.QuestController);
		}
		GClass3411 gclass3 = operationResult as GClass3411;
		if (gclass3 != null)
		{
			return new MoveOperationClass(this.method_12(), this, gclass3, gclass3.ItemsToDestroy);
		}
		GClass3417 gclass4 = operationResult as GClass3417;
		if (gclass4 != null)
		{
			return new MergeOperationClass(this.method_12(), this, gclass4);
		}
		GClass3424 gclass5 = operationResult as GClass3424;
		if (gclass5 != null)
		{
			return new SplitOperationClass(this.method_12(), this, gclass5);
		}
		GClass3431 gclass6 = operationResult as GClass3431;
		if (gclass6 != null)
		{
			return new GClass3483(this.method_12(), gclass6.Controller, gclass6);
		}
		GClass3425 gclass7 = operationResult as GClass3425;
		if (gclass7 != null)
		{
			return new TransferOperationClass(this.method_12(), this, gclass7);
		}
		GClass3426 gclass8 = operationResult as GClass3426;
		if (gclass8 != null)
		{
			return new SwapOperationClass(this.method_12(), this, gclass8, gclass8.ItemsToDestroy);
		}
		GClass3427 gclass9 = operationResult as GClass3427;
		if (gclass9 != null)
		{
			return new ApplyKeyOperationClass(this.method_12(), this, gclass9);
		}
		GClass3410 gclass10 = operationResult as GClass3410;
		if (gclass10 != null)
		{
			return new RemoveOperationClass(this.method_12(), this, new GClass3408(gclass10, this, null, null));
		}
		GClass3408 gclass11 = operationResult as GClass3408;
		if (gclass11 != null)
		{
			return new RemoveOperationClass(this.method_12(), this, gclass11);
		}
		GClass3428 gclass12 = operationResult as GClass3428;
		if (gclass12 != null)
		{
			return new FoldOperationClass(this.method_12(), this, gclass12);
		}
		GClass3438 gclass13 = operationResult as GClass3438;
		if (gclass13 != null)
		{
			return new GClass3485(this.method_12(), this, gclass13);
		}
		GClass3439 gclass14 = operationResult as GClass3439;
		if (gclass14 != null)
		{
			return new GClass3488(this.method_12(), this, gclass14);
		}
		GClass3440 gclass15 = operationResult as GClass3440;
		if (gclass15 != null)
		{
			return new GClass3486(this.method_12(), this, gclass15);
		}
		GClass3435 gclass16 = operationResult as GClass3435;
		if (gclass16 != null)
		{
			return new GClass3480(this.method_12(), this, gclass16);
		}
		GClass3436 gclass17 = operationResult as GClass3436;
		if (gclass17 != null)
		{
			return new GClass3489(this.method_12(), this, gclass17);
		}
		GClass3437 gclass18 = operationResult as GClass3437;
		if (gclass18 != null)
		{
			return new GClass3487(this.method_12(), this, gclass18);
		}
		GClass3530 gclass19 = operationResult as GClass3530;
		if (gclass19 != null)
		{
			return new GClass3481(this.method_12(), this, gclass19);
		}
		GClass3533 gclass20 = operationResult as GClass3533;
		if (gclass20 != null)
		{
			return new GClass3494(this.method_12(), this, gclass20);
		}
		GClass3531 gclass21 = operationResult as GClass3531;
		if (gclass21 != null)
		{
			return new GClass3484(this.method_12(), this, gclass21);
		}
		GClass3430 gclass22 = operationResult as GClass3430;
		if (gclass22 != null)
		{
			return this.ToggleItem(gclass22);
		}
		GClass3441 gclass23 = operationResult as GClass3441;
		if (gclass23 != null)
		{
			return new GClass3501(this.method_12(), this, gclass23);
		}
		GClass3445 gclass24 = operationResult as GClass3445;
		if (gclass24 != null)
		{
			return new GClass3496(this.method_12(), this, gclass24);
		}
		GClass3444 gclass25 = operationResult as GClass3444;
		if (gclass25 != null)
		{
			return new GClass3499(this.method_12(), this, gclass25);
		}
		GInterface431 ginterface = operationResult as GInterface431;
		if (ginterface != null)
		{
			return new GClass3513(this.method_12(), this, this.ConvertOperationResultToOperation(ginterface.OperationResult));
		}
		GInterface432 ginterface2 = operationResult as GInterface432;
		if (ginterface2 != null)
		{
			return new GClass3514(this.method_12(), this, this.ConvertOperationResultToOperation(ginterface2.OperationResult));
		}
		GClass3532 gclass26 = operationResult as GClass3532;
		if (gclass26 != null)
		{
			return new GClass3493(this.method_12(), this, gclass26);
		}
		GClass3534 gclass27 = operationResult as GClass3534;
		if (gclass27 == null)
		{
			string str = "operationResult is of unexpected type ";
			Type type = operationResult.GetType();
			throw new ArgumentException(str + ((type != null) ? type.ToString() : null));
		}
		return new GClass3497(this.method_12(), this, gclass27);
	}

	// Token: 0x0600CEDF RID: 52959 RVA: 0x005627EC File Offset: 0x005609EC
	public void RunNetworkTransaction(IRaiseEvents operationResult, Callback callback = null)
	{
		if (!this.CanExecute(operationResult))
		{
			GClass865.Log("[PurchaseTraderService] Operation can't execute internal");
			if (callback != null)
			{
				callback.Fail("Execution discarded locally");
			}
		}
		BaseInventoryOperationClass operation = this.ConvertOperationResultToOperation(operationResult);
		this.vmethod_1(operation, callback);
	}

	// Token: 0x0600CEE0 RID: 52960 RVA: 0x0056282C File Offset: 0x00560A2C
	public virtual Task<IResult> TryRunNetworkTransaction(GStruct153 operationResult, Callback callback = null)
	{
		TraderControllerClass.Class2448 @class = new TraderControllerClass.Class2448();
		@class.callback = callback;
		@class.callbackTask = new TaskCompletionSource<IResult>();
		if (operationResult.Failed)
		{
			@class.callbackTask.Fail(operationResult.Error.ToString(), 0);
		}
		else if (operationResult.Value.CanExecute(this))
		{
			this.RunNetworkTransaction(operationResult.Value, new Callback(@class.method_0));
		}
		else
		{
			@class.callbackTask.Fail("Can not execute", 0);
			Callback callback2 = @class.callback;
			if (callback2 != null)
			{
				callback2(new FailedResult("Can't execute 'operationResult.Value.CanExecute()'", 0));
			}
			GClass865.Log("[PurchaseTraderService] Operation can't execute");
		}
		return @class.callbackTask.Task;
	}

	// Token: 0x0600CEE1 RID: 52961 RVA: 0x00200296 File Offset: 0x001FE496
	public bool CanExecute(IRaiseEvents operationResult)
	{
		return operationResult != null && operationResult.CanExecute(this);
	}

	// Token: 0x0600CEE2 RID: 52962 RVA: 0x002002A4 File Offset: 0x001FE4A4
	public virtual void Examine(Item item, Callback callback = null)
	{
	}

	// Token: 0x0600CEE3 RID: 52963 RVA: 0x002002A6 File Offset: 0x001FE4A6
	public virtual bool Examined(Item item)
	{
		return true;
	}

	// Token: 0x0600CEE4 RID: 52964 RVA: 0x005628E0 File Offset: 0x00560AE0
	public bool CanThrow(Item item)
	{
		return !item.CheckAction(null).Failed && this.CanMoveDogtag(item) && InteractionsHandlerClass.Throw(item, this, true).Succeeded;
	}

	// Token: 0x0600CEE5 RID: 52965 RVA: 0x002002A9 File Offset: 0x001FE4A9
	public virtual bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
	{
		limit = -1;
		return false;
	}

	// Token: 0x0600CEE6 RID: 52966 RVA: 0x002002AF File Offset: 0x001FE4AF
	public virtual bool IsLimitedAtAddress(Item item, ItemAddress address, out int limit)
	{
		return this.IsLimitedAtAddress(item.TemplateId, address, out limit);
	}

	// Token: 0x0600CEE7 RID: 52967 RVA: 0x002002C4 File Offset: 0x001FE4C4
	public virtual bool CheckOverLimit(IEnumerable<Item> items, ItemAddress to, bool useItemCountInEquipment, out InteractionsHandlerClass.GClass1609 error)
	{
		error = null;
		return true;
	}

	// Token: 0x0600CEE8 RID: 52968 RVA: 0x002002CB File Offset: 0x001FE4CB
	public bool CanMoveDogtag(Item item)
	{
		return true;
	}

	// Token: 0x0600CEE9 RID: 52969 RVA: 0x0056291C File Offset: 0x00560B1C
	public bool CanMoveCompoundItem(Item item)
	{
		if (!(item is CompoundItem))
		{
			return true;
		}
		CantRemoveFromSlotsDuringRaidComponent itemComponent = item.GetItemComponent<CantRemoveFromSlotsDuringRaidComponent>();
		if (itemComponent == null)
		{
			return true;
		}
		GClass3391 gclass = item.CurrentAddress as GClass3391;
		return gclass == null || itemComponent.CanRemoveFromSlotDuringRaid(gclass.Slot.ID);
	}

	// Token: 0x0600CEEA RID: 52970 RVA: 0x00562964 File Offset: 0x00560B64
	public TItem FindItem<TItem>(string itemId) where TItem : Item
	{
		TItem result;
		using (GClass4062.BeginSampleWithToken("ItemController:591.FindItem", "FindItem"))
		{
			Item item;
			if (!this.TryFindItem(itemId, out item))
			{
				throw new GException16("Could not find item " + itemId + " in owner " + this.ID);
			}
			TItem titem = item as TItem;
			if (titem == null)
			{
				throw new GException16(string.Concat(new string[]
				{
					"found item is not a ",
					typeof(TItem).Name,
					". ItemID: ",
					itemId,
					", Owner ",
					this.ID
				}));
			}
			result = titem;
		}
		return result;
	}

	// Token: 0x0600CEEB RID: 52971 RVA: 0x00562A28 File Offset: 0x00560C28
	public virtual bool TryFindItem(string itemId, out Item item)
	{
		GClass3248 gclass = this.RootItem as GClass3248;
		if (gclass != null)
		{
			return gclass.TryFindItem(itemId, out item);
		}
		if (this.RootItem.Id == itemId)
		{
			item = this.RootItem;
			return true;
		}
		item = null;
		return false;
	}

	// Token: 0x0600CEEC RID: 52972 RVA: 0x002002CE File Offset: 0x001FE4CE
	public bool TryFindLocationForItem(Item item, out ItemAddress location)
	{
		location = null;
		return false;
	}

	// Token: 0x0600CEED RID: 52973 RVA: 0x00562A70 File Offset: 0x00560C70
	public virtual bool TryFindItem(Func<Item, bool> predicate, out Item result)
	{
		result = null;
		bool result2;
		using (GClass4062.BeginSampleWithToken("ItemController.TryFindItem", "TryFindItem"))
		{
			if (predicate(this.RootItem))
			{
				result = this.RootItem;
				result2 = true;
			}
			else
			{
				GClass3248 gclass = this.RootItem as GClass3248;
				if (gclass == null)
				{
					result2 = false;
				}
				else if (!gclass.TryFindItem(predicate, out result))
				{
					result2 = false;
				}
				else
				{
					result2 = true;
				}
			}
		}
		return result2;
	}

	// Token: 0x0600CEEE RID: 52974 RVA: 0x002002D4 File Offset: 0x001FE4D4
	public bool CheckCompatibility(Item item)
	{
		return true;
	}

	// Token: 0x0600CEEF RID: 52975 RVA: 0x002002D7 File Offset: 0x001FE4D7
	public virtual void OnAmmoLoadedCall(int count)
	{
	}

	// Token: 0x0600CEF0 RID: 52976 RVA: 0x002002D9 File Offset: 0x001FE4D9
	public virtual void OnAmmoUnloadedCall(int count)
	{
	}

	// Token: 0x0600CEF1 RID: 52977 RVA: 0x002002DB File Offset: 0x001FE4DB
	public virtual void OnMagazineCheckCall()
	{
	}

	// Token: 0x0600CEF2 RID: 52978 RVA: 0x002002DD File Offset: 0x001FE4DD
	public virtual void OutProcess(TraderControllerClass executor, Item item, ItemAddress from, ItemAddress to, GInterface438 operation, Callback callback)
	{
		callback.Succeed();
	}

	// Token: 0x0600CEF3 RID: 52979 RVA: 0x002002E6 File Offset: 0x001FE4E6
	public virtual void InProcess(TraderControllerClass executor, Item item, ItemAddress to, bool succeed, GInterface438 operation, Callback callback)
	{
		callback.Succeed();
	}

	// Token: 0x0600CEF4 RID: 52980 RVA: 0x00562AF0 File Offset: 0x00560CF0
	public virtual void OutProcess(Item item, ItemAddress from, ItemAddress to, GInterface438 operation, Callback callback)
	{
		IItemOwner owner = from.GetOwner();
		TraderControllerClass traderControllerClass = owner as TraderControllerClass;
		if (traderControllerClass != null)
		{
			traderControllerClass.OutProcess(this, item, from, to, operation, callback);
			return;
		}
		owner.OutProcess(item, from, to, operation, callback);
	}

	// Token: 0x0600CEF5 RID: 52981 RVA: 0x00562B2C File Offset: 0x00560D2C
	public virtual void InProcess(Item item, ItemAddress to, bool succeed, GInterface438 operation, Callback callback)
	{
		IItemOwner owner = to.GetOwner();
		TraderControllerClass traderControllerClass = owner as TraderControllerClass;
		if (traderControllerClass != null)
		{
			traderControllerClass.InProcess(this, item, to, succeed, operation, callback);
			return;
		}
		owner.InProcess(item, to, succeed, operation, callback);
	}

	// Token: 0x0600CEF6 RID: 52982 RVA: 0x002002EF File Offset: 0x001FE4EF
	public virtual bool CheckTransferOwners(Item item, ItemAddress targetAddress, out Error error)
	{
		error = null;
		return true;
	}

	// Token: 0x0600CEF7 RID: 52983 RVA: 0x00562B68 File Offset: 0x00560D68
	public void AddAndRaiseEvents(Item item, ItemAddress to)
	{
		GStruct154<GClass3405> gstruct = InteractionsHandlerClass.Add(item, to, this, false);
		if (gstruct.Failed)
		{
			this.Logger.LogError(gstruct.Error.ToString(), Array.Empty<object>());
			return;
		}
		gstruct.Value.RaiseEvents(this, CommandStatus.Begin);
		gstruct.Value.RaiseEvents(this, CommandStatus.Succeed);
	}

	// Token: 0x0600CEF8 RID: 52984 RVA: 0x002002F5 File Offset: 0x001FE4F5
	public virtual GStruct156<bool> TryThrowItem(Item item, Callback callback = null, bool silent = false)
	{
		this.ThrowItem(item, false, callback);
		return true;
	}

	// Token: 0x0600CEF9 RID: 52985 RVA: 0x00562BC0 File Offset: 0x00560DC0
	public virtual void ThrowItem(Item item, bool downDirection = false, Callback callback = null)
	{
		GStruct154<GClass3408> gstruct = InteractionsHandlerClass.Discard(item, this, true);
		if (gstruct.Failed)
		{
			if (callback != null)
			{
				callback(gstruct.ToResult());
			}
			return;
		}
		this.vmethod_1(new RemoveOperationClass(this.method_12(), this, gstruct.Value), callback);
	}

	// Token: 0x0600CEFA RID: 52986 RVA: 0x00200306 File Offset: 0x001FE506
	public virtual ToggleOperationClass ToggleItem(GClass3430 toggleResult)
	{
		return new ToggleOperationClass(this.method_12(), this, toggleResult);
	}

	// Token: 0x0600CEFB RID: 52987 RVA: 0x00200315 File Offset: 0x001FE515
	public virtual void ExecuteFaceshieldMarkOperation(FaceShieldComponent armor)
	{
		this.vmethod_1(new GClass3511(this.method_12(), this, armor), null);
	}

	// Token: 0x0600CEFC RID: 52988 RVA: 0x0020032B File Offset: 0x001FE52B
	public virtual void ExecuteStationaryOperation(StationaryWeapon stationaryWeapon, Callback callback = null)
	{
		this.vmethod_1(new GClass3518(this.method_12(), this, stationaryWeapon), callback);
	}

	// Token: 0x0600CEFD RID: 52989 RVA: 0x00200341 File Offset: 0x001FE541
	public static void RaiseCallback(IResult result, [CanBeNull] Callback callback, string operation = null)
	{
		if (result.Failed)
		{
			UnityEngine.Debug.LogErrorFormat("<color=red> operation {0} failed: {1}</color>", new object[]
			{
				operation ?? "NULL",
				result.Error
			});
		}
		if (callback != null)
		{
			callback(result);
		}
	}

	// Token: 0x0600CEFE RID: 52990 RVA: 0x0020037B File Offset: 0x001FE57B
	public virtual bool vmethod_0(BaseInventoryOperationClass operation)
	{
		return true;
	}

	// Token: 0x0600CEFF RID: 52991 RVA: 0x00562C10 File Offset: 0x00560E10
	public virtual void vmethod_1(BaseInventoryOperationClass operation, [CanBeNull] Callback callback)
	{
		TraderControllerClass.Class2449 @class = new TraderControllerClass.Class2449();
		@class.TraderControllerClass = this;
		@class.operation = operation;
		@class.callback = callback;
		if (this.vmethod_0(@class.operation))
		{
			@class.operation.method_1(new Callback(@class.method_0));
			return;
		}
		@class.operation.Dispose();
		Callback callback2 = @class.callback;
		if (callback2 == null)
		{
			return;
		}
		callback2.Fail(string.Format("Can't execute {0}", @class.operation), 1);
	}

	// Token: 0x0600CF00 RID: 52992 RVA: 0x00562C8C File Offset: 0x00560E8C
	public void method_19(GEventArgs1 args)
	{
		if (args.Status == CommandStatus.Begin)
		{
			this.method_15(args);
			return;
		}
		foreach (GEventArgs1 geventArgs in this.List_0)
		{
			if (!(geventArgs.GetType() != args.GetType()) && geventArgs.Item == args.Item)
			{
				this.RemoveActiveEvent(geventArgs);
				return;
			}
		}
		this.Logger.LogError("[{0}][{4}] {1} - No parent inventory {2} activity from item:{3}", new object[]
		{
			Time.frameCount,
			this.ID,
			args.GetType(),
			args.Item,
			this.Name
		});
	}

	// Token: 0x0600CF01 RID: 52993 RVA: 0x00562D5C File Offset: 0x00560F5C
	public void RaiseAddEvent(GEventArgs2 args)
	{
		TraderControllerClass.Class2450 @class = new TraderControllerClass.Class2450();
		@class.TraderControllerClass = this;
		this.method_19(args);
		foreach (IOnItemAdded handler in this.method_21<IOnItemAdded>())
		{
			handler.SafeOnItemAddedInvoke(args);
		}
		this.method_0(args);
		InventoryController inventoryController = this as InventoryController;
		if (inventoryController != null)
		{
			MagazineItemClass magazineItemClass = args.Item as MagazineItemClass;
			if (magazineItemClass != null && inventoryController.ID == args.To.GetOwner().ID && inventoryController.Profile.SkillsInfo.IsMagDrillsInstantCheck)
			{
				this.StrictCheckMagazine(magazineItemClass, true, inventoryController.Profile.MagDrillsMastering, false, false);
			}
			if (args.Item.QuestItem)
			{
				inventoryController.Profile.AddToCarriedQuestItems(args.Item.TemplateId);
			}
			return;
		}
		if (args.To is GClass3390)
		{
			return;
		}
		Item parentItem = args.To.Container.ParentItem;
		@class.parentMagazine = (parentItem as MagazineItemClass);
		if (@class.parentMagazine != null && args.Status == CommandStatus.Succeed)
		{
			this.CheckMagazineAmmoDepend(@class.parentMagazine, new Action(@class.method_0), false, false);
		}
	}

	// Token: 0x0600CF02 RID: 52994 RVA: 0x0020037E File Offset: 0x001FE57E
	public void RaiseExamineEvent(GEventArgs6 args)
	{
		this.method_19(args);
		this.method_2(args);
		if (args.Status == CommandStatus.Succeed && Singleton<HandbookClass>.Instantiated)
		{
			Singleton<HandbookClass>.Instance.ExamineItem(args.Item.TemplateId);
		}
	}

	// Token: 0x0600CF03 RID: 52995 RVA: 0x002003B8 File Offset: 0x001FE5B8
	public void RaiseInOutProcessEvents(GEventArgs17 args)
	{
		this.method_19(args);
	}

	// Token: 0x0600CF04 RID: 52996 RVA: 0x00562EA4 File Offset: 0x005610A4
	public void RaiseLoadMagazineEvent(GEventArgs7 args)
	{
		this.method_19(args);
		foreach (GInterface183 handler in this.method_21<GInterface183>())
		{
			handler.SafeOnLoadMagazineInvoke(args);
		}
	}

	// Token: 0x0600CF05 RID: 52997 RVA: 0x00562EF8 File Offset: 0x005610F8
	public void RaiseUnloadMagazineEvent(GEventArgs8 args)
	{
		this.method_19(args);
		foreach (GInterface184 handler in this.method_21<GInterface184>())
		{
			handler.SafeOnUnloadMagazineInvoke(args);
		}
	}

	// Token: 0x0600CF06 RID: 52998 RVA: 0x00562F4C File Offset: 0x0056114C
	public void RaiseInventoryCheckMagazine(MagazineItemClass item, float time, bool status)
	{
		foreach (GInterface185 handler in this.method_21<GInterface185>())
		{
			handler.SafeOnInventoryMagazineCheckInvoke(item, time, status);
		}
	}

	// Token: 0x0600CF07 RID: 52999 RVA: 0x00562F9C File Offset: 0x0056119C
	public void RaiseRemoveEvent(GEventArgs3 args)
	{
		TraderControllerClass.Class2451 @class = new TraderControllerClass.Class2451();
		@class.TraderControllerClass = this;
		this.method_19(args);
		this.method_1(args);
		foreach (IOnItemRemoved handler in this.method_21<IOnItemRemoved>())
		{
			handler.SafeOnItemRemovedInvoke(args);
		}
		if (args.From is GClass3390)
		{
			return;
		}
		@class.magazine = ((args.From.Container.ParentItem as MagazineItemClass) ?? (args.Item as MagazineItemClass));
		if (@class.magazine != null && args.Status == CommandStatus.Succeed)
		{
			this.CheckMagazineAmmoDepend(@class.magazine, new Action(@class.method_0), false, false);
		}
	}

	// Token: 0x0600CF08 RID: 53000 RVA: 0x00563068 File Offset: 0x00561268
	public void RaiseEvent(GEventArgs18 args)
	{
		TraderControllerClass.Class2452 @class = new TraderControllerClass.Class2452();
		@class.TraderControllerClass = this;
		foreach (GInterface186 handler in this.method_21<GInterface186>())
		{
			handler.SafeOnRefreshItemInvoke(args);
		}
		if (args.CheckMagazine)
		{
			Item item = args.Item;
			@class.magazine = (item as MagazineItemClass);
			if (@class.magazine != null)
			{
				this.CheckMagazineAmmoDepend(@class.magazine, new Action(@class.method_0), false, false);
			}
		}
		this.method_8(args);
	}

	// Token: 0x0600CF09 RID: 53001 RVA: 0x00563108 File Offset: 0x00561308
	public void method_20(MagazineItemClass magazine)
	{
		foreach (GInterface182 handler in this.method_21<GInterface182>())
		{
			handler.SafeOnMagazineChangeInvoke(magazine);
		}
	}

	// Token: 0x0600CF0A RID: 53002 RVA: 0x00563154 File Offset: 0x00561354
	public void RaiseEvent(GEventArgs13 args)
	{
		this.method_19(args);
		foreach (GInterface187 handler in this.method_21<GInterface187>())
		{
			handler.SafeOnDrainInvoke(args);
		}
	}

	// Token: 0x0600CF0B RID: 53003 RVA: 0x005631A8 File Offset: 0x005613A8
	public virtual void RaiseBindItemEvent(GEventArgs11 args)
	{
		TraderControllerClass.GClass3389 logger = this.Logger;
		string[] array = new string[6];
		array[0] = "ItemController cannot have bound items: ";
		array[1] = this.ID;
		array[2] = " - ";
		array[3] = args.Index.ToString();
		array[4] = " - ";
		int num = 5;
		Item item = args.Item;
		array[num] = ((item != null) ? item.ToString() : null);
		logger.LogWarn(string.Concat(array), Array.Empty<object>());
	}

	// Token: 0x0600CF0C RID: 53004 RVA: 0x0056321C File Offset: 0x0056141C
	public virtual void RaiseUnbindItemEvent(GEventArgs12 args)
	{
		TraderControllerClass.GClass3389 logger = this.Logger;
		string[] array = new string[6];
		array[0] = "ItemController cannot have bound items: ";
		array[1] = this.ID;
		array[2] = " - ";
		array[3] = args.Index.ToString();
		array[4] = " - ";
		int num = 5;
		Item item = args.Item;
		array[num] = ((item != null) ? item.ToString() : null);
		logger.LogWarn(string.Concat(array), Array.Empty<object>());
	}

	// Token: 0x0600CF0D RID: 53005 RVA: 0x002003C1 File Offset: 0x001FE5C1
	public virtual void CheckMagazineAmmoDepend(MagazineItemClass magazine, Action callback, bool useOperation, bool allowUncheck = false)
	{
	}

	// Token: 0x0600CF0E RID: 53006 RVA: 0x002003C3 File Offset: 0x001FE5C3
	public virtual void StrictCheckMagazine(MagazineItemClass magazine, bool status, int skill = 0, bool notify = false, bool useOperation = true)
	{
	}

	// Token: 0x0600CF0F RID: 53007 RVA: 0x002003C5 File Offset: 0x001FE5C5
	public void RaiseCreateMapMarkerEvent(GEventArgs14 args)
	{
		this.method_19(args);
		this.method_5(args);
	}

	// Token: 0x0600CF10 RID: 53008 RVA: 0x002003D5 File Offset: 0x001FE5D5
	public void RaiseEditMapMarkerEvent(GEventArgs15 args)
	{
		this.method_19(args);
		this.method_6(args);
	}

	// Token: 0x0600CF11 RID: 53009 RVA: 0x002003E5 File Offset: 0x001FE5E5
	public void RaiseDeleteMapMarkerEvent(GEventArgs16 args)
	{
		this.method_19(args);
		this.method_7(args);
	}

	// Token: 0x0600CF12 RID: 53010 RVA: 0x00563290 File Offset: 0x00561490
	public Task RunOperation(ExamineOperationClass examineOperation, Callback callback)
	{
		TraderControllerClass.Struct901 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.examineOperation = examineOperation;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<TraderControllerClass.Struct901>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600CF13 RID: 53011 RVA: 0x002003F5 File Offset: 0x001FE5F5
	public void CallPlayerExamineEvent(GEventArgs6 args)
	{
		this.method_3(args);
	}

	// Token: 0x0600CF14 RID: 53012 RVA: 0x002003FE File Offset: 0x001FE5FE
	public IEnumerable<T> method_21<T>() where T : class, GInterface179
	{
		TraderControllerClass.Class2453<T> @class = new TraderControllerClass.Class2453<T>(-2);
		@class.TraderControllerClass = this;
		return @class;
	}

	// Token: 0x0600CF15 RID: 53013 RVA: 0x0020040E File Offset: 0x001FE60E
	public ItemAddress CreateItemAddress()
	{
		return new TraderControllerClass.Class2455(this);
	}

	// Token: 0x0600CF16 RID: 53014 RVA: 0x00200416 File Offset: 0x001FE616
	public ItemAddress CreateItemAddress_1(GClass1950 descriptor)
	{
		return this.CreateItemAddress();
	}

	// Token: 0x0600CF17 RID: 53015 RVA: 0x0020041E File Offset: 0x001FE61E
	public ItemAddress ToItemAddress(GClass1950 descriptor)
	{
		return this.FindContainer(descriptor.Container).CreateItemAddress(descriptor);
	}

	// Token: 0x0600CF18 RID: 53016 RVA: 0x005632DC File Offset: 0x005614DC
	public virtual EFT.InventoryLogic.IContainer FindContainer(GClass1949 container)
	{
		if (container.ParentId == this.RootItem.Id && container.ContainerId == this.ID)
		{
			return this;
		}
		GClass3248 gclass = this.RootItem as GClass3248;
		if (gclass != null)
		{
			GClass3248 collection = gclass;
			string containerId = container.ContainerId;
			MongoID? parentId = container.ParentId;
			EFT.InventoryLogic.IContainer result;
			if (collection.TryFindContainer(containerId, (parentId != null) ? parentId.GetValueOrDefault() : null, out result))
			{
				return result;
			}
		}
		throw new GException16(string.Format("Could not find container ({0}) in owner {1}", container, this.RootItem));
	}

	// Token: 0x0600CF19 RID: 53017 RVA: 0x005633A0 File Offset: 0x005615A0
	public GStruct153 ExecutePossibleAction(ItemContextAbstractClass itemContext, Item targetItem, bool partialTransferOnly, bool simulate)
	{
		TraderControllerClass.Struct897 @struct;
		@struct.targetItem = targetItem;
		@struct.TraderControllerClass = this;
		@struct.simulate = simulate;
		@struct.item = itemContext.Item;
		GClass1550 gclass = new GClass1550(@struct.item);
		bool mergeAvailable = itemContext.MergeAvailable;
		bool splitAvailable = itemContext.SplitAvailable;
		partialTransferOnly &= itemContext.SplitAvailable;
		Error error = gclass;
		if (mergeAvailable)
		{
			if (partialTransferOnly)
			{
				return this.method_24(ref error, ref @struct);
			}
			GStruct153 result = this.method_22(ref error, ref @struct);
			if (result.Succeeded)
			{
				return result;
			}
		}
		GInterface408 ginterface = @struct.targetItem as GInterface408;
		if (ginterface != null)
		{
			GStruct153 gstruct = this.method_23(ginterface, ref error, ref @struct);
			if (gstruct.Succeeded && itemContext.IsOperationAllowed(gstruct.Value))
			{
				return gstruct;
			}
		}
		if (mergeAvailable && splitAvailable)
		{
			GStruct153 result2 = this.method_24(ref error, ref @struct);
			if (result2.Succeeded)
			{
				return result2;
			}
		}
		return error;
	}

	// Token: 0x0600CF1A RID: 53018 RVA: 0x00563484 File Offset: 0x00561684
	public GStruct153 ExecutePossibleAction(ItemContextAbstractClass itemContext, ItemAddress to, bool partialTransferOnly, bool simulate)
	{
		TraderControllerClass.Struct898 @struct;
		@struct.to = to;
		@struct.TraderControllerClass = this;
		@struct.simulate = simulate;
		@struct.item = itemContext.Item;
		GClass1557 gclass = new GClass1557(@struct.item, @struct.to.GetRootItem());
		if (@struct.to is GClass3391 && !this.Examined(@struct.item))
		{
			return new GClass1551(@struct.item);
		}
		partialTransferOnly &= itemContext.SplitAvailable;
		Error error = gclass;
		if (partialTransferOnly)
		{
			return this.method_25(ref error, ref @struct);
		}
		GStruct153 result = this.method_26(ref error, ref @struct);
		if (result.Succeeded)
		{
			return result;
		}
		if (itemContext.SplitAvailable)
		{
			result = this.method_25(ref error, ref @struct);
		}
		else
		{
			error = gclass;
		}
		if (!result.Succeeded)
		{
			return error;
		}
		return result;
	}

	// Token: 0x0600CF1B RID: 53019 RVA: 0x00563554 File Offset: 0x00561754
	[CompilerGenerated]
	public GStruct153 method_22(ref Error error, ref TraderControllerClass.Struct897 struct897_0)
	{
		GStruct154<GClass3417> value = InteractionsHandlerClass.Merge(struct897_0.item, struct897_0.targetItem, this, struct897_0.simulate);
		if (value.Failed)
		{
			InventoryError inventoryError = value.Error as InventoryError;
			if (inventoryError != null)
			{
				error = inventoryError;
			}
		}
		return value;
	}

	// Token: 0x0600CF1C RID: 53020 RVA: 0x0056359C File Offset: 0x0056179C
	[CompilerGenerated]
	public GStruct153 method_23(GInterface408 applicable, ref Error error, ref TraderControllerClass.Struct897 struct897_0)
	{
		GStruct153 result = applicable.Apply(this, struct897_0.item, int.MaxValue, struct897_0.simulate);
		if (result.Failed)
		{
			InventoryError inventoryError = result.Error as InventoryError;
			if (inventoryError != null)
			{
				error = inventoryError;
			}
		}
		return result;
	}

	// Token: 0x0600CF1D RID: 53021 RVA: 0x005635E0 File Offset: 0x005617E0
	[CompilerGenerated]
	public GStruct153 method_24(ref Error error, ref TraderControllerClass.Struct897 struct897_0)
	{
		GStruct154<GClass3425> value = InteractionsHandlerClass.TransferMax(struct897_0.item, struct897_0.targetItem, int.MaxValue, this, struct897_0.simulate);
		if (value.Failed)
		{
			InventoryError inventoryError = value.Error as InventoryError;
			if (inventoryError != null)
			{
				error = inventoryError;
			}
		}
		return value;
	}

	// Token: 0x0600CF1E RID: 53022 RVA: 0x00563630 File Offset: 0x00561830
	[CompilerGenerated]
	public GStruct153 method_25(ref Error error, ref TraderControllerClass.Struct898 struct898_0)
	{
		GStruct154<GClass3424> value = InteractionsHandlerClass.SplitMax(struct898_0.item, int.MaxValue, struct898_0.to, this, this, struct898_0.simulate);
		if (value.Failed)
		{
			InventoryError inventoryError = value.Error as InventoryError;
			if (inventoryError != null)
			{
				error = inventoryError;
			}
		}
		return value;
	}

	// Token: 0x0600CF1F RID: 53023 RVA: 0x00563680 File Offset: 0x00561880
	[CompilerGenerated]
	public GStruct153 method_26(ref Error error, ref TraderControllerClass.Struct898 struct898_0)
	{
		GStruct154<GClass3411> value = InteractionsHandlerClass.Move(struct898_0.item, struct898_0.to, this, struct898_0.simulate);
		if (value.Failed)
		{
			InventoryError inventoryError = value.Error as InventoryError;
			if (inventoryError != null)
			{
				error = inventoryError;
			}
		}
		return value;
	}

	// Token: 0x0400A13A RID: 41274
	public const int CANT_EXECUTE_ERROR_CODE = 1;

	// Token: 0x0400A13B RID: 41275
	public readonly TraderControllerClass.GClass3389 Logger;

	// Token: 0x0400A13C RID: 41276
	[CompilerGenerated]
	private Action<GEventArgs2> action_0;

	// Token: 0x0400A13D RID: 41277
	[CompilerGenerated]
	[NonSerialized]
	public ISearchController IsearchController_0;

	// Token: 0x0400A13E RID: 41278
	[CompilerGenerated]
	private Action<GEventArgs3> action_1;

	// Token: 0x0400A13F RID: 41279
	[CompilerGenerated]
	private Action<GEventArgs6> action_2;

	// Token: 0x0400A140 RID: 41280
	[CompilerGenerated]
	private Action<GEventArgs6> action_3;

	// Token: 0x0400A141 RID: 41281
	[CompilerGenerated]
	private Action<Weapon> action_4;

	// Token: 0x0400A142 RID: 41282
	[CompilerGenerated]
	private Action<GEventArgs14> action_5;

	// Token: 0x0400A143 RID: 41283
	[CompilerGenerated]
	private Action<GEventArgs15> action_6;

	// Token: 0x0400A144 RID: 41284
	[CompilerGenerated]
	private Action<GEventArgs16> action_7;

	// Token: 0x0400A145 RID: 41285
	[CompilerGenerated]
	private Action<GEventArgs18> action_8;

	// Token: 0x0400A146 RID: 41286
	[CompilerGenerated]
	private Action<GEventArgs1> action_9;

	// Token: 0x0400A147 RID: 41287
	[CompilerGenerated]
	private Action<GEventArgs1> action_10;

	// Token: 0x0400A148 RID: 41288
	[CompilerGenerated]
	private Action<bool> action_11;

	// Token: 0x0400A149 RID: 41289
	[NonSerialized]
	public HashSet<GInterface179> HashSet_0 = new HashSet<GInterface179>();

	// Token: 0x0400A14A RID: 41290
	[NonSerialized]
	public List<GInterface179> List_0_1 = new List<GInterface179>(128);

	// Token: 0x0400A14B RID: 41291
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x0400A14C RID: 41292
	[NonSerialized]
	public MongoID MongoID_0 = MongoID.Generate(true);

	// Token: 0x0400A14D RID: 41293
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A14E RID: 41294
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A14F RID: 41295
	[CompilerGenerated]
	[NonSerialized]
	public ItemFilter[] ItemFilter_0;

	// Token: 0x0400A150 RID: 41296
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A151 RID: 41297
	[CompilerGenerated]
	[NonSerialized]
	public string String_1;

	// Token: 0x0400A152 RID: 41298
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A153 RID: 41299
	[CompilerGenerated]
	[NonSerialized]
	public EOwnerType EownerType_0;

	// Token: 0x0400A154 RID: 41300
	[CompilerGenerated]
	[NonSerialized]
	public List<GEventArgs1> List_1;

	// Token: 0x0400A155 RID: 41301
	[NonSerialized]
	public List<Item> List_2 = new List<Item>();

	// Token: 0x0200319E RID: 12702
	public class Class2455 : GClass3390
	{
		// Token: 0x06014222 RID: 82466 RVA: 0x00252BBE File Offset: 0x00250DBE
		public Class2455(IItemOwner owner) : base(owner)
		{
		}
	}

	// Token: 0x0200319F RID: 12703
	public class GClass3389
	{
		// Token: 0x06014223 RID: 82467 RVA: 0x00252BC7 File Offset: 0x00250DC7
		public GClass3389(TraderControllerClass itemController)
		{
			this.Class406_0 = new TraderControllerClass.GClass3389.Class406(itemController.method_14());
		}

		// Token: 0x06014224 RID: 82468 RVA: 0x00252BE0 File Offset: 0x00250DE0
		public void LogError(string format, params object[] args)
		{
			this.Class406_0.LogError(format, args);
		}

		// Token: 0x06014225 RID: 82469 RVA: 0x00252BEF File Offset: 0x00250DEF
		public void LogWarn(string format, params object[] args)
		{
			this.Class406_0.LogWarn(format, args);
		}

		// Token: 0x06014226 RID: 82470 RVA: 0x00252BFE File Offset: 0x00250DFE
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void LogInfo(string format, params object[] args)
		{
			this.Class406_0.LogInfo(format, args);
		}

		// Token: 0x06014227 RID: 82471 RVA: 0x00252C0D File Offset: 0x00250E0D
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void LogDebug(string format, params object[] args)
		{
			this.Class406_0.LogDebug(format, args);
		}

		// Token: 0x06014228 RID: 82472 RVA: 0x00252C1C File Offset: 0x00250E1C
		[Conditional("DEBUG")]
		[Conditional("CONSOLE")]
		[Conditional("SERVER")]
		public void LogTrace(string format, params object[] args)
		{
			this.Class406_0.LogTrace(format, args);
		}

		// Token: 0x04010C44 RID: 68676
		[NonSerialized]
		public TraderControllerClass.GClass3389.Class406 Class406_0;

		// Token: 0x02003AAD RID: 15021
		public class Class406 : LoggerClass
		{
			// Token: 0x06016188 RID: 90504 RVA: 0x002699B6 File Offset: 0x00267BB6
			public Class406(string controllerDescription) : base("inventory", LoggerMode.Add, false)
			{
				this.String_0 = controllerDescription;
			}

			// Token: 0x06016189 RID: 90505 RVA: 0x007387A0 File Offset: 0x007369A0
			public override void Log(LogLevel logLevel, string format, params object[] args)
			{
				if (base.IsEnabled(logLevel))
				{
					string text = string.Format(format, args);
					base.Log(logLevel, "[{0}]{1}", new object[]
					{
						this.String_0,
						text
					});
				}
			}

			// Token: 0x0601618A RID: 90506 RVA: 0x007387E0 File Offset: 0x007369E0
			public override void LogFormat(LogType logType, string format, params object[] args)
			{
				if (base.IsEnabled(LoggerClass.ConvertLogTypeToLogLevel(logType)))
				{
					string text = string.Format(format, args);
					base.LogFormat(logType, "[{0}]{1}", new object[]
					{
						this.String_0,
						text
					});
				}
			}

			// Token: 0x04012BD9 RID: 76761
			[NonSerialized]
			public string String_0;
		}
	}

	// Token: 0x020031A0 RID: 12704
	[CompilerGenerated]
	[Serializable]
	public class Class2444
	{
		// Token: 0x0601422B RID: 82475 RVA: 0x00252C3F File Offset: 0x00250E3F
		public bool method_0(GEventArgs1 x)
		{
			return x is GEventArgs10 || x is GEventArgs9;
		}

		// Token: 0x0601422C RID: 82476 RVA: 0x00252C54 File Offset: 0x00250E54
		public bool method_1(GEventArgs1 x)
		{
			return x is GInterface418;
		}

		// Token: 0x0601422D RID: 82477 RVA: 0x00252C5F File Offset: 0x00250E5F
		public bool method_2(GEventArgs1 x)
		{
			return x is GInterface417;
		}

		// Token: 0x04010C45 RID: 68677
		public static readonly TraderControllerClass.Class2444 class2444_0 = new TraderControllerClass.Class2444();

		// Token: 0x04010C46 RID: 68678
		public static Func<GEventArgs1, bool> func_0;

		// Token: 0x04010C47 RID: 68679
		public static Func<GEventArgs1, bool> func_1;

		// Token: 0x04010C48 RID: 68680
		public static Func<GEventArgs1, bool> func_2;
	}

	// Token: 0x020031A1 RID: 12705
	[CompilerGenerated]
	public class Class2445<T> where T : GEventArgs1
	{
		// Token: 0x0601422F RID: 82479 RVA: 0x00252C72 File Offset: 0x00250E72
		public bool method_0(T activeEvent)
		{
			return this.item == null || this.item == activeEvent.Item;
		}

		// Token: 0x04010C49 RID: 68681
		public Item item;
	}

	// Token: 0x020031A2 RID: 12706
	[CompilerGenerated]
	public class Class2446
	{
		// Token: 0x06014231 RID: 82481 RVA: 0x00252C99 File Offset: 0x00250E99
		public bool method_0(GEventArgs1 activeEvent)
		{
			return this.item == activeEvent.Item;
		}

		// Token: 0x04010C4A RID: 68682
		public Item item;
	}

	// Token: 0x020031A3 RID: 12707
	[CompilerGenerated]
	public class Class2447
	{
		// Token: 0x06014233 RID: 82483 RVA: 0x00252CB1 File Offset: 0x00250EB1
		public bool method_0(Item i)
		{
			return i == this.inOutHandsProcess.Item;
		}

		// Token: 0x06014234 RID: 82484 RVA: 0x00252CC1 File Offset: 0x00250EC1
		public bool method_1(Item i)
		{
			return i == this.inOutHandsProcess.Item;
		}

		// Token: 0x04010C4B RID: 68683
		public GEventArgs17 inOutHandsProcess;
	}

	// Token: 0x020031A4 RID: 12708
	[CompilerGenerated]
	public class Class2448
	{
		// Token: 0x06014236 RID: 82486 RVA: 0x00252CD9 File Offset: 0x00250ED9
		public void method_0(IResult result)
		{
			this.callbackTask.SetResult(result);
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x04010C4C RID: 68684
		public TaskCompletionSource<IResult> callbackTask;

		// Token: 0x04010C4D RID: 68685
		public Callback callback;
	}

	// Token: 0x020031A5 RID: 12709
	[CompilerGenerated]
	public class Class2449
	{
		// Token: 0x06014238 RID: 82488 RVA: 0x006E3CBC File Offset: 0x006E1EBC
		public void method_0(IResult result)
		{
			if (!result.Succeed)
			{
				this.TraderControllerClass.Logger.LogError("[{0}][{5}] {1} - Local operation failed: {2} - {3}\r\nError: {4}", new object[]
				{
					Time.frameCount,
					this.TraderControllerClass.ID,
					this.operation.Id,
					this.operation,
					result.Error,
					this.TraderControllerClass.Name
				});
			}
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x04010C4E RID: 68686
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C4F RID: 68687
		public BaseInventoryOperationClass operation;

		// Token: 0x04010C50 RID: 68688
		public Callback callback;
	}

	// Token: 0x020031A6 RID: 12710
	[CompilerGenerated]
	public class Class2450
	{
		// Token: 0x0601423A RID: 82490 RVA: 0x00252D08 File Offset: 0x00250F08
		public void method_0()
		{
			this.TraderControllerClass.method_20(this.parentMagazine);
		}

		// Token: 0x04010C51 RID: 68689
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C52 RID: 68690
		public MagazineItemClass parentMagazine;
	}

	// Token: 0x020031A7 RID: 12711
	[CompilerGenerated]
	public class Class2451
	{
		// Token: 0x0601423C RID: 82492 RVA: 0x00252D23 File Offset: 0x00250F23
		public void method_0()
		{
			this.TraderControllerClass.method_20(this.magazine);
		}

		// Token: 0x04010C53 RID: 68691
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C54 RID: 68692
		public MagazineItemClass magazine;
	}

	// Token: 0x020031A8 RID: 12712
	[CompilerGenerated]
	public class Class2452
	{
		// Token: 0x0601423E RID: 82494 RVA: 0x00252D3E File Offset: 0x00250F3E
		public void method_0()
		{
			this.TraderControllerClass.method_20(this.magazine);
		}

		// Token: 0x04010C55 RID: 68693
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C56 RID: 68694
		public MagazineItemClass magazine;
	}

	// Token: 0x020031A9 RID: 12713
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct897
	{
		// Token: 0x04010C57 RID: 68695
		public Item item;

		// Token: 0x04010C58 RID: 68696
		public Item targetItem;

		// Token: 0x04010C59 RID: 68697
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C5A RID: 68698
		public bool simulate;
	}

	// Token: 0x020031AA RID: 12714
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct898
	{
		// Token: 0x04010C5B RID: 68699
		public Item item;

		// Token: 0x04010C5C RID: 68700
		public ItemAddress to;

		// Token: 0x04010C5D RID: 68701
		public TraderControllerClass TraderControllerClass;

		// Token: 0x04010C5E RID: 68702
		public bool simulate;
	}
}
