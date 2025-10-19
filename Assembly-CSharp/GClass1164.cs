using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.Utils;
using UnityEngine;

// Token: 0x02000AC4 RID: 2756
public class GClass1164
{
	// Token: 0x060058E0 RID: 22752 RVA: 0x003E86A8 File Offset: 0x003E68A8
	public GClass1164(SpatialAudioSystem audioSystem, SpatialAudioPoolsConfig config, AudioOcclusionSettings occlusionSettings)
	{
		this.SpatialAudioSystem_0 = audioSystem;
		this.SpatialAudioPoolsConfig_0 = config;
		this.AudioOcclusionSettings_0 = occlusionSettings;
		int size = this.SpatialAudioPoolsConfig_0.parallelPropagationCalculatorsPreCacheCount + this.SpatialAudioPoolsConfig_0.combinedCalculatorsPreCacheCount + this.SpatialAudioPoolsConfig_0.transmissionCalculatorsPoolCount;
		this.Gclass835_0 = new GClass835<GClass1164.Class799>(size, new Func<GClass1164.Class799>(GClass1164.Class800.class800_0.method_0), new Action<GClass1164.Class799>(GClass1164.Class800.class800_0.method_1), null);
	}

	// Token: 0x060058E1 RID: 22753 RVA: 0x003E8758 File Offset: 0x003E6958
	public void PreCreatePools()
	{
		this.method_0<GClass1129>(this.SpatialAudioPoolsConfig_0.parallelPropagationCalculatorsPreCacheCount, new Func<GClass1129>(this.method_1), new Action<GClass1129>(this.method_2<GClass1129>), new Action<GClass1129>(this.method_3<GClass1129>));
		this.method_0<GClass1134>(this.SpatialAudioPoolsConfig_0.combinedCalculatorsPreCacheCount, new Func<GClass1134>(this.method_4), new Action<GClass1134>(this.method_5<GClass1134>), new Action<GClass1134>(this.method_6<GClass1134>));
		this.method_0<GClass1170>(this.SpatialAudioPoolsConfig_0.transmissionCalculatorsPoolCount, new Func<GClass1170>(this.method_7), new Action<GClass1170>(this.method_8<GClass1170>), new Action<GClass1170>(this.method_9<GClass1170>));
	}

	// Token: 0x060058E2 RID: 22754 RVA: 0x003E8804 File Offset: 0x003E6A04
	public TCalculator WithdrawCalculator<TCalculator>()
	{
		GClass1164.Class802<TCalculator> @class = new GClass1164.Class802<TCalculator>();
		Type typeFromHandle = typeof(TCalculator);
		if (this.Dictionary_0.TryGetValue(typeFromHandle, out @class.info))
		{
			return GClass1163.Withdraw<TCalculator>(@class.info.size, new Func<TCalculator>(@class.method_0), new Action<TCalculator>(@class.method_1), new Action<TCalculator>(@class.method_2));
		}
		return default(TCalculator);
	}

	// Token: 0x060058E3 RID: 22755 RVA: 0x003E8874 File Offset: 0x003E6A74
	public void ReturnCalculator<TCalculator>(TCalculator calculator)
	{
		if (calculator == null)
		{
			return;
		}
		Type type = calculator.GetType();
		GClass1164.Class798 info;
		if (this.Dictionary_0.TryGetValue(type, out info))
		{
			GClass1164.Class799 @class = this.Gclass835_0.Withdraw();
			@class.Initialize(calculator, info);
			this.Queue_0.Enqueue(@class);
		}
	}

	// Token: 0x060058E4 RID: 22756 RVA: 0x003E88D0 File Offset: 0x003E6AD0
	public void UpdatePendingCalculators(int maxPerFrame = 1)
	{
		int num = 0;
		while (num < maxPerFrame && this.Queue_0.Count > 0)
		{
			GClass1164.Class799 @class = this.Queue_0.Peek();
			if (!@class.TryFinalize())
			{
				break;
			}
			this.Queue_0.Dequeue();
			this.Gclass835_0.Return(@class);
			num++;
		}
	}

	// Token: 0x060058E5 RID: 22757 RVA: 0x003E8924 File Offset: 0x003E6B24
	public void DisposePools()
	{
		while (this.Queue_0.Count > 0)
		{
			GClass1164.Class799 @class = this.Queue_0.Dequeue();
			if (!@class.TryFinalize())
			{
				@class.Info.disposer(@class.Calculator);
			}
			this.Gclass835_0.Return(@class);
		}
		this.Gclass835_0.Dispose();
		GClass1163.DisposePool<GClass1129>();
		GClass1163.DisposePool<GClass1134>();
		GClass1163.DisposePool<GClass1170>();
		GClass1163.ClearPools();
	}

	// Token: 0x060058E6 RID: 22758 RVA: 0x003E8998 File Offset: 0x003E6B98
	public void method_0<T>(int size, Func<T> creator, Action<T> resetter, Action<T> disposer)
	{
		GClass1164.Class803<T> @class = new GClass1164.Class803<T>();
		@class.creator = creator;
		@class.resetter = resetter;
		@class.disposer = disposer;
		Type typeFromHandle = typeof(T);
		Dictionary<Type, GClass1164.Class798> dictionary_ = this.Dictionary_0;
		Type key = typeFromHandle;
		GClass1164.Class798 class2 = new GClass1164.Class798();
		class2.size = size;
		class2.creator = new Func<object>(@class.method_0);
		class2.resetter = new Action<object>(@class.method_1);
		class2.disposer = new Action<object>(@class.method_2);
		class2.returner = new Action<object>(GClass1164.Class801<T>.class801_0.method_0);
		dictionary_[key] = class2;
		GClass1163.PreCreatePool<T>(size, @class.creator, @class.resetter, @class.disposer);
	}

	// Token: 0x060058E7 RID: 22759 RVA: 0x001B37FD File Offset: 0x001B19FD
	public GClass1129 method_1()
	{
		return new GClass1129(this.SpatialAudioSystem_0);
	}

	// Token: 0x060058E8 RID: 22760 RVA: 0x003E8A58 File Offset: 0x003E6C58
	public void method_2<T>(T calculator)
	{
		GClass1129 gclass = calculator as GClass1129;
		if (gclass != null)
		{
			gclass.Reset();
			if (gclass.LastHandle.IsCompleted)
			{
				gclass.ManualLateUpdate();
			}
		}
	}

	// Token: 0x060058E9 RID: 22761 RVA: 0x003E8A90 File Offset: 0x003E6C90
	public void method_3<T>(T calculator)
	{
		GClass1129 gclass = calculator as GClass1129;
		if (gclass != null)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x060058EA RID: 22762 RVA: 0x001B380A File Offset: 0x001B1A0A
	public GClass1134 method_4()
	{
		return new GClass1134(this.AudioOcclusionSettings_0, this.SpatialAudioSystem_0);
	}

	// Token: 0x060058EB RID: 22763 RVA: 0x003E8AB4 File Offset: 0x003E6CB4
	public void method_5<T>(T calculator)
	{
		GClass1134 gclass = calculator as GClass1134;
		if (gclass != null && !gclass.IsCalculating)
		{
			gclass.FinalizeAndGetAggregateResult();
		}
	}

	// Token: 0x060058EC RID: 22764 RVA: 0x003E8AE0 File Offset: 0x003E6CE0
	public void method_6<T>(T calculator)
	{
		GClass1134 gclass = calculator as GClass1134;
		if (gclass != null)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x060058ED RID: 22765 RVA: 0x001B381D File Offset: 0x001B1A1D
	public GClass1170 method_7()
	{
		return new GClass1170(this.AudioOcclusionSettings_0.transmissionSettings, new QueryParameters(this.AudioOcclusionSettings_0.commonSettings.occlusionLayerMask, false, QueryTriggerInteraction.UseGlobal, false), this.AudioOcclusionSettings_0.commonSettings.maxDistance);
	}

	// Token: 0x060058EE RID: 22766 RVA: 0x003E8B04 File Offset: 0x003E6D04
	public void method_8<T>(T calculator)
	{
		GClass1170 gclass = calculator as GClass1170;
		if (gclass != null && !gclass.IsCalculationInProgress)
		{
			gclass.CompleteCalculation();
		}
	}

	// Token: 0x060058EF RID: 22767 RVA: 0x003E8B30 File Offset: 0x003E6D30
	public void method_9<T>(T calculator)
	{
		GClass1170 gclass = calculator as GClass1170;
		if (gclass != null)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x04004D99 RID: 19865
	[NonSerialized]
	public Dictionary<Type, GClass1164.Class798> Dictionary_0 = new Dictionary<Type, GClass1164.Class798>(3);

	// Token: 0x04004D9A RID: 19866
	[NonSerialized]
	public Queue<GClass1164.Class799> Queue_0 = new Queue<GClass1164.Class799>(90);

	// Token: 0x04004D9B RID: 19867
	[NonSerialized]
	public GClass835<GClass1164.Class799> Gclass835_0;

	// Token: 0x04004D9C RID: 19868
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04004D9D RID: 19869
	[NonSerialized]
	public SpatialAudioPoolsConfig SpatialAudioPoolsConfig_0;

	// Token: 0x04004D9E RID: 19870
	[NonSerialized]
	public AudioOcclusionSettings AudioOcclusionSettings_0;

	// Token: 0x020026B1 RID: 9905
	public class Class798
	{
		// Token: 0x0400E1D5 RID: 57813
		public int size;

		// Token: 0x0400E1D6 RID: 57814
		public Func<object> creator;

		// Token: 0x0400E1D7 RID: 57815
		public Action<object> resetter;

		// Token: 0x0400E1D8 RID: 57816
		public Action<object> disposer;

		// Token: 0x0400E1D9 RID: 57817
		public Action<object> returner;
	}

	// Token: 0x020026B2 RID: 9906
	public class Class799
	{
		// Token: 0x06011A56 RID: 72278 RVA: 0x00237A15 File Offset: 0x00235C15
		public void Initialize(object calculator, GClass1164.Class798 info)
		{
			this.Calculator = calculator;
			this.Info = info;
		}

		// Token: 0x06011A57 RID: 72279 RVA: 0x00237A25 File Offset: 0x00235C25
		public void Clear()
		{
			this.Calculator = null;
			this.Info = null;
		}

		// Token: 0x06011A58 RID: 72280 RVA: 0x0066C350 File Offset: 0x0066A550
		public bool TryFinalize()
		{
			object calculator = this.Calculator;
			GClass1129 gclass = calculator as GClass1129;
			if (gclass == null)
			{
				GClass1134 gclass2 = calculator as GClass1134;
				if (gclass2 == null)
				{
					GClass1170 gclass3 = calculator as GClass1170;
					if (gclass3 == null)
					{
						this.Info.resetter(this.Calculator);
						this.Info.returner(this.Calculator);
						return true;
					}
					if (!gclass3.LastJobHandle.IsCompleted)
					{
						return false;
					}
					gclass3.CompleteCalculation();
					this.Info.resetter(gclass3);
					this.Info.returner(gclass3);
					return true;
				}
				else
				{
					if (gclass2.IsCalculating)
					{
						gclass2.ManualLateUpdate();
						return false;
					}
					gclass2.FinalizeAndGetAggregateResult();
					this.Info.resetter(gclass2);
					this.Info.returner(gclass2);
					return true;
				}
			}
			else
			{
				if (!gclass.LastHandle.IsCompleted)
				{
					return false;
				}
				gclass.ManualLateUpdate();
				this.Info.resetter(gclass);
				this.Info.returner(gclass);
				return true;
			}
		}

		// Token: 0x0400E1DA RID: 57818
		public object Calculator;

		// Token: 0x0400E1DB RID: 57819
		public GClass1164.Class798 Info;
	}

	// Token: 0x020026B3 RID: 9907
	[CompilerGenerated]
	[Serializable]
	public class Class800
	{
		// Token: 0x06011A5B RID: 72283 RVA: 0x00237A49 File Offset: 0x00235C49
		public GClass1164.Class799 method_0()
		{
			return new GClass1164.Class799();
		}

		// Token: 0x06011A5C RID: 72284 RVA: 0x00237A50 File Offset: 0x00235C50
		public void method_1(GClass1164.Class799 pr)
		{
			pr.Clear();
		}

		// Token: 0x0400E1DC RID: 57820
		public static readonly GClass1164.Class800 class800_0 = new GClass1164.Class800();

		// Token: 0x0400E1DD RID: 57821
		public static Func<GClass1164.Class799> func_0;

		// Token: 0x0400E1DE RID: 57822
		public static Action<GClass1164.Class799> action_0;
	}

	// Token: 0x020026B4 RID: 9908
	[CompilerGenerated]
	[Serializable]
	public class Class801<TCalculator>
	{
		// Token: 0x06011A5F RID: 72287 RVA: 0x00237A6C File Offset: 0x00235C6C
		public void method_0(object obj)
		{
			GClass1163.Return<TCalculator>((TCalculator)((object)obj));
		}

		// Token: 0x0400E1DF RID: 57823
		public static readonly GClass1164.Class801<TCalculator> class801_0 = new GClass1164.Class801<TCalculator>();

		// Token: 0x0400E1E0 RID: 57824
		public static Action<object> action_0;
	}

	// Token: 0x020026B5 RID: 9909
	[CompilerGenerated]
	public class Class802<T>
	{
		// Token: 0x06011A61 RID: 72289 RVA: 0x00237A81 File Offset: 0x00235C81
		public T method_0()
		{
			return (T)((object)this.info.creator());
		}

		// Token: 0x06011A62 RID: 72290 RVA: 0x00237A98 File Offset: 0x00235C98
		public void method_1(T calc)
		{
			this.info.resetter(calc);
		}

		// Token: 0x06011A63 RID: 72291 RVA: 0x00237AB0 File Offset: 0x00235CB0
		public void method_2(T calc)
		{
			this.info.disposer(calc);
		}

		// Token: 0x0400E1E1 RID: 57825
		public GClass1164.Class798 info;
	}

	// Token: 0x020026B6 RID: 9910
	[CompilerGenerated]
	public class Class803<T>
	{
		// Token: 0x06011A65 RID: 72293 RVA: 0x00237AD0 File Offset: 0x00235CD0
		public object method_0()
		{
			return this.creator();
		}

		// Token: 0x06011A66 RID: 72294 RVA: 0x00237AE2 File Offset: 0x00235CE2
		public void method_1(object obj)
		{
			this.resetter((T)((object)obj));
		}

		// Token: 0x06011A67 RID: 72295 RVA: 0x00237AF5 File Offset: 0x00235CF5
		public void method_2(object obj)
		{
			this.disposer((T)((object)obj));
		}

		// Token: 0x0400E1E2 RID: 57826
		public Func<T> creator;

		// Token: 0x0400E1E3 RID: 57827
		public Action<T> resetter;

		// Token: 0x0400E1E4 RID: 57828
		public Action<T> disposer;
	}
}
