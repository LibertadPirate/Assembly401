using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001479 RID: 5241
	public class QTEController : UIElement
	{
		// Token: 0x14000285 RID: 645
		// (add) Token: 0x0600A7F2 RID: 42994 RVA: 0x004F7F74 File Offset: 0x004F6174
		// (remove) Token: 0x0600A7F3 RID: 42995 RVA: 0x004F7FAC File Offset: 0x004F61AC
		public event Action<bool, GClass2458> OnSingleQteFinished
		{
			[CompilerGenerated]
			add
			{
				Action<bool, GClass2458> action = this.action_0;
				Action<bool, GClass2458> action2;
				do
				{
					action2 = action;
					Action<bool, GClass2458> value2 = (Action<bool, GClass2458>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool, GClass2458>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool, GClass2458> action = this.action_0;
				Action<bool, GClass2458> action2;
				do
				{
					action2 = action;
					Action<bool, GClass2458> value2 = (Action<bool, GClass2458>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool, GClass2458>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A7F4 RID: 42996 RVA: 0x004F7FE4 File Offset: 0x004F61E4
		public QTEAction method_0(QuickTimeEvent quickTimeEvent)
		{
			QTEController.Class2017 @class = new QTEController.Class2017();
			@class.quickTimeEvent = quickTimeEvent;
			QteTemplate qteTemplate = this._qteTemplates.FirstOrDefault(new Func<QteTemplate, bool>(@class.method_0));
			if (qteTemplate.Action == null)
			{
				throw new Exception(string.Format("There is no qte template with action type {0}", @class.quickTimeEvent.Type));
			}
			QTEAction qteaction = UnityEngine.Object.Instantiate<QTEAction>(qteTemplate.Action, base.transform, false);
			qteaction.RectTransform().anchorMin = @class.quickTimeEvent.Position;
			qteaction.RectTransform().anchorMax = @class.quickTimeEvent.Position;
			qteaction.RectTransform().anchoredPosition = Vector2.zero;
			this.list_0.Add(qteaction.gameObject);
			return qteaction;
		}

		// Token: 0x0600A7F5 RID: 42997 RVA: 0x004F80A4 File Offset: 0x004F62A4
		public Task<bool> method_1(QuickTimeEvent quickTimeEvent)
		{
			QTEController.Struct698 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.qtecontroller_0 = this;
			@struct.quickTimeEvent = quickTimeEvent;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QTEController.Struct698>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A7F6 RID: 42998 RVA: 0x004F80F0 File Offset: 0x004F62F0
		public Task<GClass2458> StartQteBySequence(IEnumerable<QuickTimeEvent> qteDatas)
		{
			QTEController.Struct699 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2458>.Create();
			@struct.qtecontroller_0 = this;
			@struct.qteDatas = qteDatas;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<QTEController.Struct699>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A7F7 RID: 42999 RVA: 0x004F813C File Offset: 0x004F633C
		public void Stop()
		{
			foreach (GameObject obj in this.list_0.Where(new Func<GameObject, bool>(QTEController.Class2016.class2016_0.method_0)))
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.list_0.Clear();
			this.compositeDisposableClass.Dispose();
		}

		// Token: 0x040087C2 RID: 34754
		[SerializeField]
		private QteTemplate[] _qteTemplates;

		// Token: 0x040087C3 RID: 34755
		[SerializeField]
		private bool _isLoop;

		// Token: 0x040087C4 RID: 34756
		private IEnumerable<QuickTimeEvent> ienumerable_0;

		// Token: 0x040087C5 RID: 34757
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x040087C6 RID: 34758
		private readonly List<GameObject> list_0 = new List<GameObject>(20);

		// Token: 0x040087C7 RID: 34759
		private GClass2458 gclass2458_0 = new GClass2458();

		// Token: 0x040087C8 RID: 34760
		private bool bool_0;

		// Token: 0x040087C9 RID: 34761
		[CompilerGenerated]
		private Action<bool, GClass2458> action_0;

		// Token: 0x02002E22 RID: 11810
		[CompilerGenerated]
		[Serializable]
		public class Class2016
		{
			// Token: 0x060135B9 RID: 79289 RVA: 0x0024A46F File Offset: 0x0024866F
			public bool method_0(GameObject spawnedQte)
			{
				return spawnedQte;
			}

			// Token: 0x04010078 RID: 65656
			public static readonly QTEController.Class2016 class2016_0 = new QTEController.Class2016();

			// Token: 0x04010079 RID: 65657
			public static Func<GameObject, bool> func_0;
		}

		// Token: 0x02002E23 RID: 11811
		[CompilerGenerated]
		public class Class2017
		{
			// Token: 0x060135BB RID: 79291 RVA: 0x0024A47F File Offset: 0x0024867F
			public bool method_0(QteTemplate q)
			{
				return q.Type == this.quickTimeEvent.Type;
			}

			// Token: 0x0401007A RID: 65658
			public QuickTimeEvent quickTimeEvent;
		}

		// Token: 0x02002E24 RID: 11812
		[CompilerGenerated]
		public class Class2018
		{
			// Token: 0x060135BD RID: 79293 RVA: 0x0024A49C File Offset: 0x0024869C
			public bool method_0()
			{
				return this.cancellationToken.IsCancellationRequested;
			}

			// Token: 0x0401007B RID: 65659
			public CancellationToken cancellationToken;
		}
	}
}
