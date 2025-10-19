using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020004A0 RID: 1184
public class AITaskManager
{
	// Token: 0x06002817 RID: 10263 RVA: 0x00312B20 File Offset: 0x00310D20
	public AITaskManager()
	{
		this.SimpleTasks = new List<AITaskManager.GClass607>(32);
		this.SimpleTaskById = new Dictionary<int, AITaskManager.GClass607>(32);
		this.SimpleTaskDataPool = new Queue<AITaskManager.GClass607>(32);
		this.RegularTasks = new Dictionary<EAITaskGroupType, AITaskManager.Class284>
		{
			{
				EAITaskGroupType.LookSensor,
				new AITaskManager.Class284(0.1f, 10, 0.6f)
			}
		};
		this.DisposeInfoPerUpdatable = new Dictionary<GInterface13, ValueTuple<EAITaskGroupType, int>>(16);
	}

	// Token: 0x06002818 RID: 10264 RVA: 0x0019160A File Offset: 0x0018F80A
	public void Update()
	{
		this.method_0();
		this.method_1();
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x00312B8C File Offset: 0x00310D8C
	public int RegisterDelayedTask(float delay, Action task)
	{
		AITaskManager.GClass607 gclass = this.method_2(task, delay, null);
		this.SimpleTasks.Add(gclass);
		this.SimpleTaskById[gclass.Id] = gclass;
		return gclass.Id;
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x00312BC8 File Offset: 0x00310DC8
	public int RegisterDelayedTask(BotOwner bot, float delay, Action task)
	{
		AITaskManager.GClass607 gclass = this.method_2(task, delay, bot);
		this.SimpleTasks.Add(gclass);
		this.SimpleTaskById[gclass.Id] = gclass;
		return gclass.Id;
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x00312C04 File Offset: 0x00310E04
	public void CancelDelayedTask(int taskId)
	{
		AITaskManager.GClass607 gclass;
		if (this.SimpleTaskById.TryGetValue(taskId, out gclass))
		{
			gclass.IsCancelRequested = true;
		}
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x00312C28 File Offset: 0x00310E28
	public void RegisterRegularTask(EAITaskGroupType group, GInterface13 task)
	{
		int item = this.RegularTasks[group].AddNewTask(task);
		this.DisposeInfoPerUpdatable[task] = new ValueTuple<EAITaskGroupType, int>(group, item);
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x00312C5C File Offset: 0x00310E5C
	public void UnregisterRegularTask(GInterface13 regularTask)
	{
		ValueTuple<EAITaskGroupType, int> valueTuple;
		if (!this.DisposeInfoPerUpdatable.TryGetValue(regularTask, out valueTuple))
		{
			return;
		}
		this.RegularTasks[valueTuple.Item1].RemoveTask(valueTuple.Item2);
		this.DisposeInfoPerUpdatable.Remove(regularTask);
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x00312CA4 File Offset: 0x00310EA4
	public void Dispose()
	{
		foreach (KeyValuePair<EAITaskGroupType, AITaskManager.Class284> keyValuePair in this.RegularTasks)
		{
			keyValuePair.Value.Dispose();
		}
		this.RegularTasks.Clear();
		this.DisposeInfoPerUpdatable.Clear();
		foreach (AITaskManager.GClass607 gclass in this.SimpleTasks)
		{
			gclass.Dispose();
		}
		this.SimpleTasks.Clear();
		this.SimpleTaskDataPool.Clear();
		this.SimpleTaskById.Clear();
	}

	// Token: 0x0600281F RID: 10271 RVA: 0x00312D74 File Offset: 0x00310F74
	public void method_0()
	{
		for (int i = 0; i < this.SimpleTasks.Count; i++)
		{
			AITaskManager.GClass607 gclass = this.SimpleTasks[i];
			if (gclass.IsCancelRequested)
			{
				this.SimpleTasks.RemoveAt(i);
				this.SimpleTaskById.Remove(gclass.Id);
				i--;
				this.method_3(gclass);
			}
			else if (Time.time - gclass.StartTime >= gclass.Delay)
			{
				bool flag = true;
				try
				{
					if (gclass.Bot == null || gclass.Bot.BotState == EBotState.Active)
					{
						gclass.Task();
					}
				}
				catch (Exception e)
				{
					GClass398.Instance.LogException(e);
					flag = false;
				}
				finally
				{
					this.SimpleTasks.RemoveAt(i);
					this.SimpleTaskById.Remove(gclass.Id);
					i--;
					if (flag)
					{
						this.method_3(gclass);
					}
				}
			}
		}
	}

	// Token: 0x06002820 RID: 10272 RVA: 0x00312E78 File Offset: 0x00311078
	public void method_1()
	{
		foreach (KeyValuePair<EAITaskGroupType, AITaskManager.Class284> keyValuePair in this.RegularTasks)
		{
			keyValuePair.Value.UpdateGroup();
		}
	}

	// Token: 0x06002821 RID: 10273 RVA: 0x00312ED4 File Offset: 0x003110D4
	public AITaskManager.GClass607 method_2(Action task, float delay, BotOwner bot)
	{
		AITaskManager.GClass607 gclass;
		if (this.SimpleTaskDataPool.Count > 0)
		{
			gclass = this.SimpleTaskDataPool.Dequeue();
		}
		else
		{
			gclass = new AITaskManager.GClass607();
		}
		int simpleTasksIdCounter = this.SimpleTasksIdCounter;
		this.SimpleTasksIdCounter = simpleTasksIdCounter + 1;
		int id = simpleTasksIdCounter;
		gclass.Init(id, task, delay, Time.time, bot);
		return gclass;
	}

	// Token: 0x06002822 RID: 10274 RVA: 0x00191618 File Offset: 0x0018F818
	public void method_3(AITaskManager.GClass607 data)
	{
		data.Dispose();
		this.SimpleTaskDataPool.Enqueue(data);
	}

	// Token: 0x04001BCB RID: 7115
	[NonSerialized]
	public List<AITaskManager.GClass607> SimpleTasks;

	// Token: 0x04001BCC RID: 7116
	[NonSerialized]
	public Dictionary<int, AITaskManager.GClass607> SimpleTaskById;

	// Token: 0x04001BCD RID: 7117
	[NonSerialized]
	public int SimpleTasksIdCounter;

	// Token: 0x04001BCE RID: 7118
	[NonSerialized]
	public Dictionary<EAITaskGroupType, AITaskManager.Class284> RegularTasks;

	// Token: 0x04001BCF RID: 7119
	[NonSerialized]
	public Dictionary<GInterface13, ValueTuple<EAITaskGroupType, int>> DisposeInfoPerUpdatable;

	// Token: 0x04001BD0 RID: 7120
	[NonSerialized]
	public Queue<AITaskManager.GClass607> SimpleTaskDataPool;

	// Token: 0x020022E3 RID: 8931
	public class GClass607
	{
		// Token: 0x06010F52 RID: 69458 RVA: 0x0023075E File Offset: 0x0022E95E
		public void Init(int id, Action task, float delay, float startTime, BotOwner bot)
		{
			this.Bot = bot;
			this.Id = id;
			this.Task = task;
			this.Delay = delay;
			this.StartTime = startTime;
		}

		// Token: 0x06010F53 RID: 69459 RVA: 0x00230785 File Offset: 0x0022E985
		public void Dispose()
		{
			this.Id = -1;
			this.Task = null;
			this.StartTime = 0f;
			this.Delay = 0f;
			this.IsCancelRequested = false;
		}

		// Token: 0x0400D1E8 RID: 53736
		public int Id;

		// Token: 0x0400D1E9 RID: 53737
		public Action Task;

		// Token: 0x0400D1EA RID: 53738
		public float Delay;

		// Token: 0x0400D1EB RID: 53739
		public float StartTime;

		// Token: 0x0400D1EC RID: 53740
		public bool IsCancelRequested;

		// Token: 0x0400D1ED RID: 53741
		public BotOwner Bot;
	}

	// Token: 0x020022E4 RID: 8932
	public class Class284
	{
		// Token: 0x06010F55 RID: 69461 RVA: 0x002307BA File Offset: 0x0022E9BA
		public Class284(float defaultUpdPeriod, int avgTaskCount, float maxUpdPeriod)
		{
			this.DefaultUpdatePeriod = defaultUpdPeriod;
			this.AverageTaskCount = avgTaskCount;
			this.MaxUpdatePeriod = maxUpdPeriod;
			this.Datas = new List<AITaskManager.Class284.Class285>(16);
			this.DataById = new Dictionary<int, AITaskManager.Class284.Class285>(16);
		}

		// Token: 0x06010F56 RID: 69462 RVA: 0x00646B54 File Offset: 0x00644D54
		public int AddNewTask(GInterface13 updatable)
		{
			int int_ = this.Int_0;
			this.Int_0++;
			AITaskManager.Class284.Class285 @class = new AITaskManager.Class284.Class285
			{
				Id = int_,
				Updatable = updatable,
				LastUpdateTime = -1f
			};
			this.Datas.Add(@class);
			this.DataById[int_] = @class;
			return int_;
		}

		// Token: 0x06010F57 RID: 69463 RVA: 0x002307F1 File Offset: 0x0022E9F1
		public void RemoveTask(int id)
		{
			this.DataById[id].RemoveRequested = true;
		}

		// Token: 0x06010F58 RID: 69464 RVA: 0x00646BB0 File Offset: 0x00644DB0
		public void UpdateGroup()
		{
			if (this.Datas.Count == 0)
			{
				return;
			}
			float num = (this.Datas.Count > this.AverageTaskCount) ? ((float)this.Datas.Count / (float)this.AverageTaskCount) : 1f;
			float num2 = this.DefaultUpdatePeriod * num;
			if (num2 > this.MaxUpdatePeriod)
			{
				num2 = this.MaxUpdatePeriod;
			}
			float num3 = num2 / Time.deltaTime;
			int num4 = Mathf.CeilToInt((float)this.Datas.Count / num3);
			int num5 = this.Int_1 + 1;
			if (num5 >= this.Datas.Count)
			{
				num5 = 0;
			}
			int num6 = 0;
			while (num6 < this.Datas.Count && num4 > 0)
			{
				AITaskManager.Class284.Class285 @class = this.Datas[num5];
				if (@class.RemoveRequested)
				{
					this.Datas.RemoveAt(num5);
					this.DataById.Remove(@class.Id);
					num5--;
				}
				else
				{
					float num7 = Time.time - @class.LastUpdateTime;
					if (num7 >= num2)
					{
						num4--;
						@class.Updatable.AIPeriodicUpdate(num7);
						@class.LastUpdateTime = Time.time;
					}
				}
				this.Int_1 = num5;
				num5++;
				if (num5 >= this.Datas.Count)
				{
					num5 = 0;
				}
				num6++;
			}
		}

		// Token: 0x06010F59 RID: 69465 RVA: 0x00230805 File Offset: 0x0022EA05
		public void Dispose()
		{
			this.Datas.Clear();
			this.DataById.Clear();
		}

		// Token: 0x0400D1EE RID: 53742
		public readonly float DefaultUpdatePeriod;

		// Token: 0x0400D1EF RID: 53743
		public readonly int AverageTaskCount;

		// Token: 0x0400D1F0 RID: 53744
		public readonly float MaxUpdatePeriod;

		// Token: 0x0400D1F1 RID: 53745
		public readonly List<AITaskManager.Class284.Class285> Datas;

		// Token: 0x0400D1F2 RID: 53746
		public readonly Dictionary<int, AITaskManager.Class284.Class285> DataById;

		// Token: 0x0400D1F3 RID: 53747
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D1F4 RID: 53748
		[NonSerialized]
		public int Int_1;

		// Token: 0x0200392F RID: 14639
		public class Class285
		{
			// Token: 0x04012681 RID: 75393
			public int Id;

			// Token: 0x04012682 RID: 75394
			public GInterface13 Updatable;

			// Token: 0x04012683 RID: 75395
			public float LastUpdateTime;

			// Token: 0x04012684 RID: 75396
			public bool RemoveRequested;
		}
	}
}
