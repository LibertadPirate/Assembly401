using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Dialogs;

// Token: 0x02001C64 RID: 7268
public class GClass3667 : IEnumerable<GClass3667.GStruct430>, IEnumerable, IDisposable
{
	// Token: 0x1400039B RID: 923
	// (add) Token: 0x0600DC27 RID: 56359 RVA: 0x005838A4 File Offset: 0x00581AA4
	// (remove) Token: 0x0600DC28 RID: 56360 RVA: 0x005838DC File Offset: 0x00581ADC
	public event Action<GClass3667.GStruct430> OnLineAdded
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3667.GStruct430> action = this.action_0;
			Action<GClass3667.GStruct430> action2;
			do
			{
				action2 = action;
				Action<GClass3667.GStruct430> value2 = (Action<GClass3667.GStruct430>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3667.GStruct430>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3667.GStruct430> action = this.action_0;
			Action<GClass3667.GStruct430> action2;
			do
			{
				action2 = action;
				Action<GClass3667.GStruct430> value2 = (Action<GClass3667.GStruct430>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3667.GStruct430>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600DC29 RID: 56361 RVA: 0x00209A3D File Offset: 0x00207C3D
	public GClass3667(int capacity = 100)
	{
		this.Int_1 = capacity;
		this.Queue_0 = new Queue<GClass3667.GStruct430>(this.Int_1);
	}

	// Token: 0x0600DC2A RID: 56362 RVA: 0x00583914 File Offset: 0x00581B14
	public void AddLine(GClass3625 line)
	{
		GClass3667.GStruct430 gstruct = new GClass3667.GStruct430(line.DialogSide, line.SpeakerName, line.LineTextConstructor);
		if (this.Queue_0.Count == this.Int_1)
		{
			this.Queue_0.Dequeue();
		}
		this.Queue_0.Enqueue(gstruct);
		Action<GClass3667.GStruct430> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(gstruct);
	}

	// Token: 0x0600DC2B RID: 56363 RVA: 0x00209A5D File Offset: 0x00207C5D
	public void Dispose()
	{
		this.Queue_0.Clear();
	}

	// Token: 0x0600DC2C RID: 56364 RVA: 0x00209A6A File Offset: 0x00207C6A
	public IEnumerator<GClass3667.GStruct430> GetEnumerator()
	{
		return this.Queue_0.GetEnumerator();
	}

	// Token: 0x0600DC2D RID: 56365 RVA: 0x00209A7C File Offset: 0x00207C7C
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600DC2E RID: 56366 RVA: 0x00209A84 File Offset: 0x00207C84
	public override string ToString()
	{
		return string.Join("\n", this.Queue_0.Select(new Func<GClass3667.GStruct430, string>(GClass3667.Class2633.class2633_0.method_0)));
	}

	// Token: 0x0400A7C8 RID: 42952
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x0400A7C9 RID: 42953
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400A7CA RID: 42954
	[NonSerialized]
	public Queue<GClass3667.GStruct430> Queue_0;

	// Token: 0x0400A7CB RID: 42955
	[CompilerGenerated]
	private Action<GClass3667.GStruct430> action_0;

	// Token: 0x0200330B RID: 13067
	public readonly struct GStruct430
	{
		// Token: 0x1700331B RID: 13083
		// (get) Token: 0x060146E6 RID: 83686 RVA: 0x0025601F File Offset: 0x0025421F
		public string Line
		{
			get
			{
				return this.Gclass3623_0.GetFirstPersonPhrase();
			}
		}

		// Token: 0x1700331C RID: 13084
		// (get) Token: 0x060146E7 RID: 83687 RVA: 0x0025602C File Offset: 0x0025422C
		public string SpeakerName { get; }

		// Token: 0x060146E8 RID: 83688 RVA: 0x00256034 File Offset: 0x00254234
		public GStruct430(EDialogSide dialogSide, string speakerName, GClass3623 textConstructor)
		{
			this.SpeakerName = speakerName;
			this.DialogSide = dialogSide;
			this.Gclass3623_0 = textConstructor;
		}

		// Token: 0x04011141 RID: 69953
		public readonly EDialogSide DialogSide;

		// Token: 0x04011142 RID: 69954
		[NonSerialized]
		public GClass3623 Gclass3623_0;

		// Token: 0x04011143 RID: 69955
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x0200330C RID: 13068
	[CompilerGenerated]
	[Serializable]
	public class Class2633
	{
		// Token: 0x060146EB RID: 83691 RVA: 0x0025605F File Offset: 0x0025425F
		public string method_0(GClass3667.GStruct430 l)
		{
			return l.Line;
		}

		// Token: 0x04011144 RID: 69956
		public static readonly GClass3667.Class2633 class2633_0 = new GClass3667.Class2633();

		// Token: 0x04011145 RID: 69957
		public static Func<GClass3667.GStruct430, string> func_0;
	}
}
