using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001F46 RID: 8006
public abstract class GClass3819<T, U> : IDisposable, IEnumerable<KeyValuePair<T, U>>, IEnumerable where U : GInterface489
{
	// Token: 0x17002968 RID: 10600
	// (get) Token: 0x0600F6DD RID: 63197 RVA: 0x0021E5AB File Offset: 0x0021C7AB
	// (set) Token: 0x0600F6DE RID: 63198 RVA: 0x0021E5B3 File Offset: 0x0021C7B3
	public bool Boolean_0 { get; set; }

	// Token: 0x17002969 RID: 10601
	[CanBeNull]
	public U this[T item]
	{
		get
		{
			return this.Dictionary_0[item];
		}
	}

	// Token: 0x14000407 RID: 1031
	// (add) Token: 0x0600F6E0 RID: 63200 RVA: 0x005EC1C0 File Offset: 0x005EA3C0
	// (remove) Token: 0x0600F6E1 RID: 63201 RVA: 0x005EC1F8 File Offset: 0x005EA3F8
	public event Action Event_0
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000408 RID: 1032
	// (add) Token: 0x0600F6E2 RID: 63202 RVA: 0x005EC230 File Offset: 0x005EA430
	// (remove) Token: 0x0600F6E3 RID: 63203 RVA: 0x005EC268 File Offset: 0x005EA468
	public event Action<T, U> OnItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<T, U> action = this.Action_1;
			Action<T, U> action2;
			do
			{
				action2 = action;
				Action<T, U> value2 = (Action<T, U>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T, U>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T, U> action = this.Action_1;
			Action<T, U> action2;
			do
			{
				action2 = action;
				Action<T, U> value2 = (Action<T, U>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T, U>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600F6E4 RID: 63204 RVA: 0x005EC2A0 File Offset: 0x005EA4A0
	public int IndexOf(U view)
	{
		GClass3819<T, U>.Class3144 @class = new GClass3819<T, U>.Class3144();
		@class.view = view;
		T key = this.Dictionary_0.FirstOrDefault(new Func<KeyValuePair<T, U>, bool>(@class.method_0)).Key;
		return this.List_0.IndexOf(key);
	}

	// Token: 0x1700296A RID: 10602
	// (get) Token: 0x0600F6E5 RID: 63205 RVA: 0x0021E5CA File Offset: 0x0021C7CA
	public List<T> Keys
	{
		get
		{
			return this.List_0.ToList<T>();
		}
	}

	// Token: 0x0600F6E6 RID: 63206 RVA: 0x0021E5D7 File Offset: 0x0021C7D7
	public U ViewAt(int index)
	{
		return this.Dictionary_0[this.method_0(index)];
	}

	// Token: 0x0600F6E7 RID: 63207 RVA: 0x0021E5EB File Offset: 0x0021C7EB
	public T method_0(int index)
	{
		return this.List_0[index];
	}

	// Token: 0x1700296B RID: 10603
	// (get) Token: 0x0600F6E8 RID: 63208 RVA: 0x0021E5F9 File Offset: 0x0021C7F9
	public int Count
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x0600F6E9 RID: 63209 RVA: 0x0021E606 File Offset: 0x0021C806
	public void method_1(List<T> order, Func<T, U> itemViewFactory, Func<T, Transform> container, Action<T, U> showAction, bool destroyOnKill = true)
	{
		this.Boolean_0 = true;
		this.List_0 = order;
		this.Func_0 = itemViewFactory;
		this.Func_1 = container;
		this.Action_2 = showAction;
		this.Bool_1 = destroyOnKill;
	}

	// Token: 0x0600F6EA RID: 63210 RVA: 0x005EC2E8 File Offset: 0x005EA4E8
	public U method_2(U template)
	{
		GameObject gameObject = template.GameObject;
		if (gameObject == null)
		{
			return default(U);
		}
		return UnityEngine.Object.Instantiate<GameObject>(gameObject, null, false).GetComponent<U>();
	}

	// Token: 0x0600F6EB RID: 63211 RVA: 0x005EC324 File Offset: 0x005EA524
	public void method_3(T item)
	{
		if (!this.Boolean_0)
		{
			return;
		}
		if (this.Dictionary_0.ContainsKey(item))
		{
			return;
		}
		U u = this.Func_0(item);
		if (u == null)
		{
			return;
		}
		Transform transform = this.Func_1(item);
		int num = transform.childCount - this.Dictionary_0.Count;
		u.Transform.SetParent(transform, false);
		this.Action_2(item, u);
		this.Dictionary_0[item] = u;
		int num2 = this.List_0.IndexOf(item);
		if (num2 < 0)
		{
			this.List_0.Add(item);
			Action action_ = this.Action_0;
			if (action_ != null)
			{
				action_();
			}
			Action<T, U> action_2 = this.Action_1;
			if (action_2 == null)
			{
				return;
			}
			action_2(item, u);
			return;
		}
		else
		{
			if (num2 == 0)
			{
				u.Transform.SetSiblingIndex(num);
				return;
			}
			T key = this.List_0[num2 - 1];
			while (num2 > 0 && !this.Dictionary_0.ContainsKey(key))
			{
				key = this.List_0[--num2 - 1];
			}
			if (num2 == 0)
			{
				u.Transform.SetSiblingIndex(num);
				return;
			}
			Transform transform2 = u.Transform;
			int num3 = num;
			U u2 = this.Dictionary_0[key];
			transform2.SetSiblingIndex(num3 + u2.Transform.GetSiblingIndex() + 1);
			return;
		}
	}

	// Token: 0x0600F6EC RID: 63212 RVA: 0x005EC48C File Offset: 0x005EA68C
	public void UpdateItems(Action<U> updateAction)
	{
		foreach (KeyValuePair<T, U> keyValuePair in this.Dictionary_0)
		{
			updateAction(keyValuePair.Value);
		}
	}

	// Token: 0x0600F6ED RID: 63213 RVA: 0x0021E634 File Offset: 0x0021C834
	public void OrderByDescending<TKey>(Func<T, TKey> order)
	{
		this.List_0 = this.Dictionary_0.Keys.OrderByDescending(order).ToList<T>();
		this.UpdateOrder(this.List_0);
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F6EE RID: 63214 RVA: 0x0021E66E File Offset: 0x0021C86E
	public void OrderBy<TKey>(Func<T, TKey> order, IComparer<TKey> comparer)
	{
		this.List_0 = this.Dictionary_0.Keys.OrderBy(order, comparer).ToList<T>();
		this.UpdateOrder(this.List_0);
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F6EF RID: 63215 RVA: 0x005EC4E8 File Offset: 0x005EA6E8
	public void UpdateOrder(IEnumerable<T> orderedItems)
	{
		foreach (T key in orderedItems)
		{
			U u;
			this.Dictionary_0.TryGetValue(key, out u);
			if (u != null)
			{
				u.Transform.SetAsLastSibling();
			}
		}
	}

	// Token: 0x0600F6F0 RID: 63216 RVA: 0x005EC554 File Offset: 0x005EA754
	public void FilterBy(Func<T, bool> condition = null)
	{
		foreach (KeyValuePair<T, U> keyValuePair in this.Dictionary_0)
		{
			T t;
			U u;
			keyValuePair.Deconstruct(out t, out u);
			T arg = t;
			U u2 = u;
			u2.GameObject.SetActive(condition == null || condition(arg));
		}
	}

	// Token: 0x0600F6F1 RID: 63217 RVA: 0x0021E6A9 File Offset: 0x0021C8A9
	public bool Any()
	{
		return this.Dictionary_0.Any<KeyValuePair<T, U>>();
	}

	// Token: 0x0600F6F2 RID: 63218 RVA: 0x0021E6B6 File Offset: 0x0021C8B6
	public bool Contains(T key)
	{
		return this.Dictionary_0.ContainsKey(key);
	}

	// Token: 0x0600F6F3 RID: 63219 RVA: 0x0021E6C4 File Offset: 0x0021C8C4
	public KeyValuePair<T, U> Last()
	{
		return this.Dictionary_0.Last<KeyValuePair<T, U>>();
	}

	// Token: 0x0600F6F4 RID: 63220 RVA: 0x005EC5D4 File Offset: 0x005EA7D4
	public U Add(T item)
	{
		if (!this.Boolean_0)
		{
			return default(U);
		}
		if (this.Dictionary_0.ContainsKey(item))
		{
			string str = "element ";
			T t = item;
			Debug.LogError(str + ((t != null) ? t.ToString() : null) + " is already in list");
			return default(U);
		}
		this.method_3(item);
		return this.Dictionary_0[item];
	}

	// Token: 0x0600F6F5 RID: 63221 RVA: 0x005EC64C File Offset: 0x005EA84C
	public void Remove(T item)
	{
		U view;
		if (this.Dictionary_0.TryGetValue(item, out view))
		{
			this.method_4(view);
			this.Dictionary_0.Remove(item);
		}
		this.List_0.Remove(item);
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F6F6 RID: 63222 RVA: 0x0021E6D1 File Offset: 0x0021C8D1
	public void method_4(U view)
	{
		view.Dispose();
		if (this.Bool_1)
		{
			UnityEngine.Object.Destroy(view.GameObject);
		}
	}

	// Token: 0x0600F6F7 RID: 63223 RVA: 0x0021E6FA File Offset: 0x0021C8FA
	public IEnumerator<KeyValuePair<T, U>> GetEnumerator()
	{
		GClass3819<T, U>.Class3145 @class = new GClass3819<T, U>.Class3145(0);
		@class.gclass3819_0 = this;
		return @class;
	}

	// Token: 0x0600F6F8 RID: 63224 RVA: 0x0021E709 File Offset: 0x0021C909
	public IEnumerator GetEnumerator_1()
	{
		GClass3819<T, U>.Class3146 @class = new GClass3819<T, U>.Class3146(0);
		@class.gclass3819_0 = this;
		return @class;
	}

	// Token: 0x0600F6F9 RID: 63225 RVA: 0x005EC69C File Offset: 0x005EA89C
	public virtual void Clear()
	{
		foreach (U view in this.Dictionary_0.Values)
		{
			this.method_4(view);
		}
		this.Dictionary_0.Clear();
		this.List_0.Clear();
		Action action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600F6FA RID: 63226 RVA: 0x0021E718 File Offset: 0x0021C918
	public void SoftDispose()
	{
		this.Clear();
	}

	// Token: 0x0600F6FB RID: 63227 RVA: 0x0021E720 File Offset: 0x0021C920
	public virtual void Dispose()
	{
		this.Boolean_0 = false;
		this.Clear();
	}

	// Token: 0x0600F6FC RID: 63228 RVA: 0x0021E72F File Offset: 0x0021C92F
	public GClass3819()
	{
	}

	// Token: 0x0400BD3A RID: 48442
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400BD3B RID: 48443
	[NonSerialized]
	public List<T> List_0 = new List<T>();

	// Token: 0x0400BD3C RID: 48444
	[NonSerialized]
	public Dictionary<T, U> Dictionary_0 = new Dictionary<T, U>();

	// Token: 0x0400BD3D RID: 48445
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400BD3E RID: 48446
	[CompilerGenerated]
	[NonSerialized]
	public Action<T, U> Action_1;

	// Token: 0x0400BD3F RID: 48447
	[NonSerialized]
	public Func<T, U> Func_0;

	// Token: 0x0400BD40 RID: 48448
	[NonSerialized]
	public Func<T, Transform> Func_1;

	// Token: 0x0400BD41 RID: 48449
	[NonSerialized]
	public Action<T, U> Action_2;

	// Token: 0x0400BD42 RID: 48450
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02003657 RID: 13911
	[CompilerGenerated]
	public class Class3144
	{
		// Token: 0x060150FD RID: 86269 RVA: 0x00709A3C File Offset: 0x00707C3C
		public bool method_0(KeyValuePair<T, U> kvp)
		{
			U value = kvp.Value;
			return value.Equals(this.view);
		}

		// Token: 0x04011D01 RID: 72961
		public U view;
	}
}
