using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.Quests;

// Token: 0x0200213C RID: 8508
public class TaskConditionCounterClass
{
	// Token: 0x14000468 RID: 1128
	// (add) Token: 0x060109A4 RID: 68004 RVA: 0x006336DC File Offset: 0x006318DC
	// (remove) Token: 0x060109A5 RID: 68005 RVA: 0x00633714 File Offset: 0x00631914
	public event Action<TaskConditionCounterClass> OnValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<TaskConditionCounterClass> action = this.action_0;
			Action<TaskConditionCounterClass> action2;
			do
			{
				action2 = action;
				Action<TaskConditionCounterClass> value2 = (Action<TaskConditionCounterClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<TaskConditionCounterClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<TaskConditionCounterClass> action = this.action_0;
			Action<TaskConditionCounterClass> action2;
			do
			{
				action2 = action;
				Action<TaskConditionCounterClass> value2 = (Action<TaskConditionCounterClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<TaskConditionCounterClass>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002C00 RID: 11264
	// (get) Token: 0x060109A6 RID: 68006 RVA: 0x0022CBD4 File Offset: 0x0022ADD4
	// (set) Token: 0x060109A7 RID: 68007 RVA: 0x0022CBDC File Offset: 0x0022ADDC
	public int Value
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			if (this.Int_0 == value)
			{
				return;
			}
			this.Int_0 = value;
			Action<TaskConditionCounterClass> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this);
		}
	}

	// Token: 0x060109A8 RID: 68008 RVA: 0x0022CC00 File Offset: 0x0022AE00
	public TaskConditionCounterClass(GClass2227 descriptor)
	{
		this.Id = descriptor.Id;
		this.Value = descriptor.Value;
		this.String_0 = descriptor.SourceId;
		this.Type = descriptor.Type;
	}

	// Token: 0x060109A9 RID: 68009 RVA: 0x0063374C File Offset: 0x0063194C
	public TaskConditionCounterClass(IConditional source, Condition template)
	{
		this.Id = template.id;
		this.Type = template.GetType().Name.ReplaceFirst("Condition", "");
		this.Template = template;
		this.Conditional = source;
	}

	// Token: 0x17002C01 RID: 11265
	// (get) Token: 0x060109AA RID: 68010 RVA: 0x0022CC38 File Offset: 0x0022AE38
	public string SourceId
	{
		get
		{
			IConditional conditional = this.Conditional;
			string result;
			if (conditional != null)
			{
				if ((result = conditional.Id) != null)
				{
					return result;
				}
			}
			result = this.String_0;
			return result;
		}
	}

	// Token: 0x060109AB RID: 68011 RVA: 0x0022CC56 File Offset: 0x0022AE56
	public override string ToString()
	{
		return string.Format("{0}:{1} >> {2}", "TaskConditionCounter", this.Id, this.Template);
	}

	// Token: 0x060109AC RID: 68012 RVA: 0x0022CC78 File Offset: 0x0022AE78
	public void Reset()
	{
		this.Int_0 = 0;
	}

	// Token: 0x0400CC0B RID: 52235
	[CompilerGenerated]
	private Action<TaskConditionCounterClass> action_0;

	// Token: 0x0400CC0C RID: 52236
	public readonly MongoID Id;

	// Token: 0x0400CC0D RID: 52237
	public readonly string Type;

	// Token: 0x0400CC0E RID: 52238
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CC0F RID: 52239
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CC10 RID: 52240
	public Condition Template;

	// Token: 0x0400CC11 RID: 52241
	public IConditional Conditional;
}
