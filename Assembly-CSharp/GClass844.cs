using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020006A9 RID: 1705
public class GClass844
{
	// Token: 0x06003878 RID: 14456 RVA: 0x0034DC14 File Offset: 0x0034BE14
	public void Update()
	{
		int num = 0;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			Stack<IEnumerator> stack = this.List_0[i];
			this.method_0(stack);
			if (stack.Count == 0)
			{
				this.List_0.RemoveAt(i);
				i--;
			}
			num++;
			if ((float)num > 10000f)
			{
				Debug.LogError("More ");
				return;
			}
		}
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x0034DC80 File Offset: 0x0034BE80
	public void method_0(Stack<IEnumerator> coroutineStack)
	{
		IEnumerator enumerator = coroutineStack.Peek();
		bool flag = enumerator.MoveNext();
		int num = 0;
		while (enumerator.Current is IEnumerator)
		{
			num++;
			if ((float)num > 10000f)
			{
				Debug.LogError("More ");
				return;
			}
			coroutineStack.Push((IEnumerator)enumerator.Current);
			enumerator = (IEnumerator)enumerator.Current;
			flag = enumerator.MoveNext();
		}
		if (!flag)
		{
			coroutineStack.Pop();
		}
	}

	// Token: 0x0600387A RID: 14458 RVA: 0x0034DCF4 File Offset: 0x0034BEF4
	public void StartCoroutine(IEnumerator coroutine)
	{
		Stack<IEnumerator> stack = new Stack<IEnumerator>();
		stack.Push(coroutine);
		this.List_0.Add(stack);
		this.method_0(stack);
	}

	// Token: 0x04002C6C RID: 11372
	public BotOwner Bo;

	// Token: 0x04002C6D RID: 11373
	[NonSerialized]
	public List<Stack<IEnumerator>> List_0 = new List<Stack<IEnumerator>>();
}
