using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Cinemachine;
using CustomPlayerLoopSystem;
using EFT.UI;
using UnityEngine;

namespace EFT.Utilities
{
	// Token: 0x020015A3 RID: 5539
	[RequireComponent(typeof(CinemachinePathBase))]
	public class AutoCameraController : MonoBehaviour
	{
		// Token: 0x140002AD RID: 685
		// (add) Token: 0x0600AF16 RID: 44822 RVA: 0x0050E6D4 File Offset: 0x0050C8D4
		// (remove) Token: 0x0600AF17 RID: 44823 RVA: 0x0050E70C File Offset: 0x0050C90C
		public event Action OnComplete
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001AD0 RID: 6864
		// (get) Token: 0x0600AF18 RID: 44824 RVA: 0x001EC7F2 File Offset: 0x001EA9F2
		public bool IsComplete
		{
			get
			{
				return this.bool_2;
			}
		}

		// Token: 0x17001AD1 RID: 6865
		// (get) Token: 0x0600AF19 RID: 44825 RVA: 0x001EC7FA File Offset: 0x001EA9FA
		public bool IsProcess
		{
			get
			{
				return this.bool_3;
			}
		}

		// Token: 0x17001AD2 RID: 6866
		// (get) Token: 0x0600AF1A RID: 44826 RVA: 0x001EC802 File Offset: 0x001EAA02
		// (set) Token: 0x0600AF1B RID: 44827 RVA: 0x001EC80A File Offset: 0x001EAA0A
		public float CurrentWaypointIndex { get; set; }

		// Token: 0x17001AD3 RID: 6867
		// (get) Token: 0x0600AF1C RID: 44828 RVA: 0x001EC813 File Offset: 0x001EAA13
		// (set) Token: 0x0600AF1D RID: 44829 RVA: 0x001EC81B File Offset: 0x001EAA1B
		public bool IsFpsIndependent { get; set; }

		// Token: 0x17001AD4 RID: 6868
		// (get) Token: 0x0600AF1E RID: 44830 RVA: 0x001EC824 File Offset: 0x001EAA24
		// (set) Token: 0x0600AF1F RID: 44831 RVA: 0x001EC82C File Offset: 0x001EAA2C
		public bool WaitStableFPS { get; set; }

		// Token: 0x17001AD5 RID: 6869
		// (get) Token: 0x0600AF20 RID: 44832 RVA: 0x001EC835 File Offset: 0x001EAA35
		// (set) Token: 0x0600AF21 RID: 44833 RVA: 0x001EC83D File Offset: 0x001EAA3D
		public int WaitStableFPSSampleCount { get; set; } = 120;

		// Token: 0x17001AD6 RID: 6870
		// (get) Token: 0x0600AF22 RID: 44834 RVA: 0x001EC846 File Offset: 0x001EAA46
		// (set) Token: 0x0600AF23 RID: 44835 RVA: 0x001EC84E File Offset: 0x001EAA4E
		public float WaitStableFPSDeltaThreshold { get; set; } = 0.02f;

		// Token: 0x17001AD7 RID: 6871
		// (get) Token: 0x0600AF24 RID: 44836 RVA: 0x001EC857 File Offset: 0x001EAA57
		// (set) Token: 0x0600AF25 RID: 44837 RVA: 0x001EC85F File Offset: 0x001EAA5F
		public int IdleFrameCount { get; set; }

		// Token: 0x140002AE RID: 686
		// (add) Token: 0x0600AF26 RID: 44838 RVA: 0x0050E744 File Offset: 0x0050C944
		// (remove) Token: 0x0600AF27 RID: 44839 RVA: 0x0050E77C File Offset: 0x0050C97C
		public event Action OnSampleFrameUpdate
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140002AF RID: 687
		// (add) Token: 0x0600AF28 RID: 44840 RVA: 0x0050E7B4 File Offset: 0x0050C9B4
		// (remove) Token: 0x0600AF29 RID: 44841 RVA: 0x0050E7EC File Offset: 0x0050C9EC
		public event Action OnSampleFrameEnd
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600AF2A RID: 44842 RVA: 0x001EC868 File Offset: 0x001EAA68
		public void Awake()
		{
			this.CamVM.enabled = false;
		}

		// Token: 0x0600AF2B RID: 44843 RVA: 0x0050E824 File Offset: 0x0050CA24
		public void Setup()
		{
			this.cinemachineTrackedDolly_0 = this.CamVM.GetCinemachineComponent<CinemachineTrackedDolly>();
			this.cinemachineTrackedDolly_0.m_PathPosition = 0f;
			this.bool_2 = false;
			this.CurrentWaypointIndex = 0f;
			if (this.gameObject_0 == null)
			{
				this.gameObject_0 = new GameObject("[Temp Point]");
				this.gameObject_0.transform.SetParent(base.transform, false);
			}
			if (this.WaitStableFPS)
			{
				this.double_0 = new double[this.WaitStableFPSSampleCount];
			}
			if (this.queue_0 == null)
			{
				this.queue_0 = new Queue<ValueTuple<AutoCameraController.PointAction, Transform>>();
			}
			this.queue_0.Enqueue(new ValueTuple<AutoCameraController.PointAction, Transform>(new AutoCameraController.PointAction
			{
				Action = AutoCameraController.EAction.AimForward
			}, null));
			foreach (AutoCameraController.PointAction pointAction in this.Points.OrderBy(new Func<AutoCameraController.PointAction, float>(AutoCameraController.Class2121.class2121_0.method_0)))
			{
				Transform item = null;
				if (pointAction.Action == AutoCameraController.EAction.AimObject)
				{
					item = GClass6.FindObjectByFullPath(pointAction.StringValue);
				}
				this.queue_0.Enqueue(new ValueTuple<AutoCameraController.PointAction, Transform>(pointAction, item));
			}
			this.cinemachineTrackedDolly_0.m_Path.InvalidateDistanceCache();
			this.CamVM.enabled = true;
		}

		// Token: 0x0600AF2C RID: 44844 RVA: 0x0050E98C File Offset: 0x0050CB8C
		public void ManualUpdate(float deltaTime)
		{
			if (this.bool_2)
			{
				return;
			}
			this.bool_3 = true;
			this.float_2 -= deltaTime;
			if (this.float_2 > 0f)
			{
				return;
			}
			if (this.WaitStableFPS)
			{
				if (!this.method_0())
				{
					return;
				}
				this.WaitStableFPS = false;
			}
			if (this.int_3 < this.IdleFrameCount)
			{
				this.int_3++;
				return;
			}
			this.int_3 = 0;
			try
			{
				Action action = this.action_1;
				if (action != null)
				{
					action();
				}
				EndOfFrame.OnUpdate += this.method_2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			float num = this.IsFpsIndependent ? (1f / this.Speed) : (this.Speed * deltaTime);
			this.cinemachineTrackedDolly_0.m_PathPosition += num;
			this.CamVM.ForceCameraPosition(Vector3.zero, this.cinemachineTrackedDolly_0.m_Path.EvaluateOrientationAtUnit(this.cinemachineTrackedDolly_0.m_PathPosition, this.cinemachineTrackedDolly_0.m_PositionUnits));
			this.CurrentWaypointIndex = this.cinemachineTrackedDolly_0.m_Path.ToNativePathUnits(this.cinemachineTrackedDolly_0.m_PathPosition, CinemachinePathBase.PositionUnits.Distance);
			if (this.queue_0.Count > 0)
			{
				ValueTuple<AutoCameraController.PointAction, Transform> valueTuple = this.queue_0.Peek();
				AutoCameraController.PointAction item = valueTuple.Item1;
				Transform item2 = valueTuple.Item2;
				if (item.Index <= this.CurrentWaypointIndex)
				{
					this.queue_0.Dequeue();
					switch (item.Action)
					{
					case AutoCameraController.EAction.None:
						break;
					case AutoCameraController.EAction.AimObject:
						this.CamVM.LookAt = item2;
						break;
					case AutoCameraController.EAction.AimPoint:
						this.gameObject_0.transform.position = item.VectorValue;
						this.CamVM.LookAt = this.gameObject_0.transform;
						break;
					case AutoCameraController.EAction.AimForward:
						this.CamVM.LookAt = this.gameObject_0.transform;
						break;
					case AutoCameraController.EAction.Wait:
						this.float_2 = item.FloatValue;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					this.pointAction_0 = item;
				}
			}
			if (this.pointAction_0.Action == AutoCameraController.EAction.AimForward)
			{
				Quaternion rotation = this.cinemachineTrackedDolly_0.m_Path.EvaluateOrientationAtUnit(this.cinemachineTrackedDolly_0.m_PathPosition + this.Speed / 2f, this.cinemachineTrackedDolly_0.m_PositionUnits);
				Vector3 a = this.cinemachineTrackedDolly_0.m_Path.EvaluatePositionAtUnit(this.cinemachineTrackedDolly_0.m_PathPosition + this.Speed / 2f, this.cinemachineTrackedDolly_0.m_PositionUnits);
				this.gameObject_0.transform.position = a + rotation * Vector3.forward;
			}
			if (this.cinemachineTrackedDolly_0.m_PathPosition >= this.cinemachineTrackedDolly_0.m_Path.PathLength)
			{
				this.method_1();
			}
		}

		// Token: 0x0600AF2D RID: 44845 RVA: 0x0050EC5C File Offset: 0x0050CE5C
		public void Clear()
		{
			this.CamVM.enabled = false;
			this.cinemachineTrackedDolly_0.m_PathPosition = 0f;
			this.CurrentWaypointIndex = 0f;
			Queue<ValueTuple<AutoCameraController.PointAction, Transform>> queue = this.queue_0;
			if (queue != null)
			{
				queue.Clear();
			}
			if (!this.bool_2)
			{
				this.method_1();
			}
		}

		// Token: 0x0600AF2E RID: 44846 RVA: 0x0050ECB0 File Offset: 0x0050CEB0
		public bool method_0()
		{
			double num;
			double num2;
			double num3;
			double num4;
			double num5;
			double num6;
			double num7;
			double num8;
			double num9;
			double num10;
			double num11;
			MonoBehaviourSingleton<PreloaderUI>.Instance.FPSCounter.GetPerformanceState(out this.double_0[this.int_2], out num, out num2, out num3, out num4, out num5, out num6, out num7, out num8, out num9, out num10, out num11);
			this.int_2 = (this.int_2 + 1) % this.WaitStableFPSSampleCount;
			double num12 = 0.0;
			for (int i = 0; i < this.WaitStableFPSSampleCount; i++)
			{
				num12 += this.double_0[i];
			}
			num12 /= (double)this.WaitStableFPSSampleCount;
			for (int j = 0; j < this.WaitStableFPSSampleCount; j++)
			{
				if (Math.Abs(num12 - this.double_0[j]) / num12 > (double)this.WaitStableFPSDeltaThreshold)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600AF2F RID: 44847 RVA: 0x0050ED70 File Offset: 0x0050CF70
		public void method_1()
		{
			this.bool_3 = false;
			this.bool_2 = true;
			try
			{
				Action action = this.action_0;
				if (action != null)
				{
					action();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0600AF30 RID: 44848 RVA: 0x001EC876 File Offset: 0x001EAA76
		public void OnDestroy()
		{
			this.queue_0 = null;
		}

		// Token: 0x0600AF32 RID: 44850 RVA: 0x001EC89A File Offset: 0x001EAA9A
		[CompilerGenerated]
		public void method_2()
		{
			EndOfFrame.OnUpdate -= this.method_2;
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04008DD1 RID: 36305
		private const string string_0 = "Debug/AutoCamera";

		// Token: 0x04008DD2 RID: 36306
		public CinemachineVirtualCamera CamVM;

		// Token: 0x04008DD3 RID: 36307
		public float Speed;

		// Token: 0x04008DD4 RID: 36308
		public AutoCameraController.PointAction[] Points;

		// Token: 0x04008DD5 RID: 36309
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008DD6 RID: 36310
		[CompilerGenerated]
		private float float_0;

		// Token: 0x04008DD7 RID: 36311
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04008DD8 RID: 36312
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x04008DD9 RID: 36313
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04008DDA RID: 36314
		[CompilerGenerated]
		private float float_1;

		// Token: 0x04008DDB RID: 36315
		[CompilerGenerated]
		private int int_1;

		// Token: 0x04008DDC RID: 36316
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x04008DDD RID: 36317
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x04008DDE RID: 36318
		private CinemachineTrackedDolly cinemachineTrackedDolly_0;

		// Token: 0x04008DDF RID: 36319
		private Queue<ValueTuple<AutoCameraController.PointAction, Transform>> queue_0;

		// Token: 0x04008DE0 RID: 36320
		private float float_2;

		// Token: 0x04008DE1 RID: 36321
		private bool bool_2;

		// Token: 0x04008DE2 RID: 36322
		private bool bool_3;

		// Token: 0x04008DE3 RID: 36323
		private GameObject gameObject_0;

		// Token: 0x04008DE4 RID: 36324
		private AutoCameraController.PointAction pointAction_0;

		// Token: 0x04008DE5 RID: 36325
		private double[] double_0;

		// Token: 0x04008DE6 RID: 36326
		private int int_2;

		// Token: 0x04008DE7 RID: 36327
		private int int_3;

		// Token: 0x02002EFD RID: 12029
		[Serializable]
		public enum EAction
		{
			// Token: 0x040103D7 RID: 66519
			None,
			// Token: 0x040103D8 RID: 66520
			AimObject,
			// Token: 0x040103D9 RID: 66521
			AimPoint,
			// Token: 0x040103DA RID: 66522
			AimForward,
			// Token: 0x040103DB RID: 66523
			Wait
		}

		// Token: 0x02002EFE RID: 12030
		[Serializable]
		public struct PointAction
		{
			// Token: 0x040103DC RID: 66524
			public float Index;

			// Token: 0x040103DD RID: 66525
			public AutoCameraController.EAction Action;

			// Token: 0x040103DE RID: 66526
			public string StringValue;

			// Token: 0x040103DF RID: 66527
			public float FloatValue;

			// Token: 0x040103E0 RID: 66528
			public Vector3 VectorValue;
		}

		// Token: 0x02002EFF RID: 12031
		[CompilerGenerated]
		[Serializable]
		public class Class2121
		{
			// Token: 0x060137E5 RID: 79845 RVA: 0x0024BAE2 File Offset: 0x00249CE2
			public float method_0(AutoCameraController.PointAction o)
			{
				return o.Index;
			}

			// Token: 0x040103E1 RID: 66529
			public static readonly AutoCameraController.Class2121 class2121_0 = new AutoCameraController.Class2121();

			// Token: 0x040103E2 RID: 66530
			public static Func<AutoCameraController.PointAction, float> func_0;
		}
	}
}
