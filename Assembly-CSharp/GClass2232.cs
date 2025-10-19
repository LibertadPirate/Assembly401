using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;

// Token: 0x020011AD RID: 4525
public class GClass2232
{
	// Token: 0x06008E54 RID: 36436 RVA: 0x001D777E File Offset: 0x001D597E
	public GClass2232(Dictionary<MongoID, int> variables)
	{
		this.Dictionary_0 = variables;
	}

	// Token: 0x170015A5 RID: 5541
	// (get) Token: 0x06008E55 RID: 36437 RVA: 0x001D778D File Offset: 0x001D598D
	public IReadOnlyDictionary<MongoID, int> Values
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x14000210 RID: 528
	// (add) Token: 0x06008E56 RID: 36438 RVA: 0x004A5304 File Offset: 0x004A3504
	// (remove) Token: 0x06008E57 RID: 36439 RVA: 0x004A533C File Offset: 0x004A353C
	public event Action<MongoID, int> OnVariableChanged
	{
		[CompilerGenerated]
		add
		{
			Action<MongoID, int> action = this.action_0;
			Action<MongoID, int> action2;
			do
			{
				action2 = action;
				Action<MongoID, int> value2 = (Action<MongoID, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongoID, int> action = this.action_0;
			Action<MongoID, int> action2;
			do
			{
				action2 = action;
				Action<MongoID, int> value2 = (Action<MongoID, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06008E58 RID: 36440 RVA: 0x004A5374 File Offset: 0x004A3574
	public void SetVariableValue(MongoID variableId, int value)
	{
		int num;
		if (this.Dictionary_0.TryGetValue(variableId, out num) && num == value)
		{
			return;
		}
		this.Dictionary_0[variableId] = value;
		Action<MongoID, int> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(variableId, value);
	}

	// Token: 0x06008E59 RID: 36441 RVA: 0x001D7795 File Offset: 0x001D5995
	public int GetVariableValue(MongoID variableId)
	{
		return this.Dictionary_0.GetValueOrDefault(variableId, 0);
	}

	// Token: 0x06008E5A RID: 36442 RVA: 0x004A53B8 File Offset: 0x004A35B8
	public GStruct154<GClass3444> CreateSetVariableResult(MongoID variableId, int value, bool simulate)
	{
		int variableValue = this.GetVariableValue(variableId);
		if (!simulate)
		{
			this.SetVariableValue(variableId, value);
		}
		return new GClass3444(this, variableId, value, variableValue);
	}

	// Token: 0x04007657 RID: 30295
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_0;

	// Token: 0x04007658 RID: 30296
	[CompilerGenerated]
	private Action<MongoID, int> action_0;
}
