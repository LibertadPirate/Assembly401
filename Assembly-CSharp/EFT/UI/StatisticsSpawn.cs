using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI.SessionEnd;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E86 RID: 7814
	public class StatisticsSpawn : UIElement
	{
		// Token: 0x0600F119 RID: 61721 RVA: 0x005D6498 File Offset: 0x005D4698
		public void method_0(Profile profile, SessionCountersClass counters, StatisticsSpawn.EStatisticsType type)
		{
			StatisticsSpawn.Class3004 @class = new StatisticsSpawn.Class3004();
			@class.statisticsSpawn_0 = this;
			@class.cancellationToken = base.CancellationToken;
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
			}
			List<SessionResultStatistics.GClass3857> list = new List<SessionResultStatistics.GClass3857>();
			GClass3791 gclass = new GClass3791(type, profile, counters, list);
			gclass.AddOverallStats();
			gclass.AddStandingStats();
			gclass.AddHealthStats();
			gclass.AddLootingStats();
			gclass.AddDailyStats();
			gclass.AddBattleStats();
			@class.currentViewCount = 0;
			@class.currentGroup = this.method_1();
			@class.prevGroupView = null;
			@class.updateParents = new List<ValueTuple<StatGroupView, StatGroupView>>();
			@class.viewList = this.UI.AddViewListAsync<SessionResultStatistics.GClass3857, StatGroupView>(list, this._statGroupViewTemplate, this._statsContainer, new Action<SessionResultStatistics.GClass3857, StatGroupView>(@class.method_0));
			@class.method_1().HandleExceptions();
		}

		// Token: 0x0600F11A RID: 61722 RVA: 0x005D6564 File Offset: 0x005D4764
		public GameObject method_1()
		{
			StatisticsSpawn.Class3005 @class = new StatisticsSpawn.Class3005();
			if (this._horizontalGroup == null)
			{
				return this._statsContainer.gameObject;
			}
			@class.group = UnityEngine.Object.Instantiate<HorizontalLayoutGroup>(this._horizontalGroup, this._statsContainer);
			@class.group.gameObject.SetActive(true);
			this.UI.AddDisposable(new Action(@class.method_0));
			return @class.group.gameObject;
		}

		// Token: 0x0400B7D8 RID: 47064
		[SerializeField]
		private StatGroupView _statGroupViewTemplate;

		// Token: 0x0400B7D9 RID: 47065
		[SerializeField]
		private Transform _statsContainer;

		// Token: 0x0400B7DA RID: 47066
		[SerializeField]
		private HorizontalLayoutGroup _horizontalGroup;

		// Token: 0x02003573 RID: 13683
		public enum EStatisticsType
		{
			// Token: 0x040119FD RID: 72189
			Overall,
			// Token: 0x040119FE RID: 72190
			Session
		}

		// Token: 0x02003574 RID: 13684
		public enum EStatGroupLayoutType
		{
			// Token: 0x04011A00 RID: 72192
			Default,
			// Token: 0x04011A01 RID: 72193
			SameColumn
		}

		// Token: 0x02003575 RID: 13685
		[CompilerGenerated]
		public class Class3004
		{
			// Token: 0x06014ECA RID: 85706 RVA: 0x007026E0 File Offset: 0x007008E0
			public void method_0(SessionResultStatistics.GClass3857 group, StatGroupView groupView)
			{
				groupView.Show(group);
				if (this.statisticsSpawn_0._horizontalGroup == null)
				{
					return;
				}
				if (group.LayoutType == StatisticsSpawn.EStatGroupLayoutType.SameColumn && this.prevGroupView != null)
				{
					groupView.gameObject.SetActive(false);
					this.updateParents.Add(new ValueTuple<StatGroupView, StatGroupView>(groupView, this.prevGroupView));
					return;
				}
				if (this.currentViewCount % 2 == 0)
				{
					this.currentGroup = this.statisticsSpawn_0.method_1();
				}
				int num = this.currentViewCount;
				this.currentViewCount = num + 1;
				groupView.transform.SetParent(this.currentGroup.transform);
				this.prevGroupView = groupView;
			}

			// Token: 0x06014ECB RID: 85707 RVA: 0x0070278C File Offset: 0x0070098C
			public Task method_1()
			{
				StatisticsSpawn.Class3004.Struct1109 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class3004_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<StatisticsSpawn.Class3004.Struct1109>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x04011A02 RID: 72194
			public StatisticsSpawn statisticsSpawn_0;

			// Token: 0x04011A03 RID: 72195
			public StatGroupView prevGroupView;

			// Token: 0x04011A04 RID: 72196
			public List<ValueTuple<StatGroupView, StatGroupView>> updateParents;

			// Token: 0x04011A05 RID: 72197
			public int currentViewCount;

			// Token: 0x04011A06 RID: 72198
			public GameObject currentGroup;

			// Token: 0x04011A07 RID: 72199
			public GClass3820<SessionResultStatistics.GClass3857, StatGroupView> viewList;

			// Token: 0x04011A08 RID: 72200
			public CancellationToken cancellationToken;

			// Token: 0x02003AD2 RID: 15058
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1109 : IAsyncStateMachine
			{
				// Token: 0x060161E8 RID: 90600 RVA: 0x0073B878 File Offset: 0x00739A78
				public void MoveNext()
				{
					int num = this.int_0;
					StatisticsSpawn.Class3004 @class = this.class3004_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							taskAwaiter_ = @class.viewList.InitTask.GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								int num2 = 0;
								num = 0;
								this.int_0 = num2;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, StatisticsSpawn.Class3004.Struct1109>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							int num3 = -1;
							num = -1;
							this.int_0 = num3;
						}
						taskAwaiter_.GetResult();
						if (!@class.cancellationToken.IsCancellationRequested && @class.updateParents.Count != 0)
						{
							List<ValueTuple<StatGroupView, StatGroupView>>.Enumerator enumerator = @class.updateParents.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									ValueTuple<StatGroupView, StatGroupView> valueTuple = enumerator.Current;
									StatGroupView item = valueTuple.Item1;
									StatGroupView item2 = valueTuple.Item2;
									item.transform.SetParent(item2.transform);
									item.gameObject.SetActive(true);
								}
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)enumerator).Dispose();
								}
							}
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x060161E9 RID: 90601 RVA: 0x00269CE0 File Offset: 0x00267EE0
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C8D RID: 76941
				public int int_0;

				// Token: 0x04012C8E RID: 76942
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012C8F RID: 76943
				public StatisticsSpawn.Class3004 class3004_0;

				// Token: 0x04012C90 RID: 76944
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}

		// Token: 0x02003576 RID: 13686
		[CompilerGenerated]
		public class Class3005
		{
			// Token: 0x06014ECD RID: 85709 RVA: 0x0025B2D8 File Offset: 0x002594D8
			public void method_0()
			{
				UnityEngine.Object.Destroy(this.group.gameObject);
			}

			// Token: 0x04011A09 RID: 72201
			public HorizontalLayoutGroup group;
		}
	}
}
