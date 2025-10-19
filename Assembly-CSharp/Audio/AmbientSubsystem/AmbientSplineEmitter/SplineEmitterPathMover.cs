using System;
using System.Collections;
using System.Collections.Generic;
using Audio.AmbientSubsystem.PathMoverStrategy;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B87 RID: 2951
	public class SplineEmitterPathMover : BaseSplineEmitterCalculator
	{
		// Token: 0x06005C75 RID: 23669 RVA: 0x001B5F9B File Offset: 0x001B419B
		public override void Init(Transform target)
		{
			base.Init(target);
			this.method_0();
			this.method_2();
			this.SetMovementStrategy(this.MovementStrategy);
			this.method_3();
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x003F38D0 File Offset: 0x003F1AD0
		public void method_0()
		{
			int num = (this.Points.Length - 1) / 3;
			this.float_1 = new float[num];
			this.float_2 = 0f;
			for (int i = 0; i < num; i++)
			{
				int startIndex = i * 3;
				this.float_1[i] = this.method_1(startIndex);
				this.float_2 += this.float_1[i];
			}
		}

		// Token: 0x06005C77 RID: 23671 RVA: 0x003F3938 File Offset: 0x003F1B38
		public float method_1(int startIndex)
		{
			float num = 0f;
			Vector3 a = this.Points[startIndex];
			for (float num2 = 0f; num2 <= 1f; num2 += 0.01f)
			{
				Vector3 point = GClass1280.GetPoint(this.Points[startIndex], this.Points[startIndex + 1], this.Points[startIndex + 2], this.Points[startIndex + 3], num2);
				num += Vector3.Distance(a, point);
				a = point;
			}
			return num;
		}

		// Token: 0x06005C78 RID: 23672 RVA: 0x003F39BC File Offset: 0x003F1BBC
		public void method_2()
		{
			this.dictionary_0[EMovementStrategy.Forward] = new GClass1192(this, this._splineEmitter, this.Points, this.float_1, this.float_2);
			this.dictionary_0[EMovementStrategy.Backward] = new GClass1191(this, this._splineEmitter, this.Points, this.float_1, this.float_2);
			this.dictionary_0[EMovementStrategy.Random] = new GClass1193(this, this._splineEmitter, this.Points, this.float_1, this.float_2);
			this.ginterface106_0 = this.dictionary_0[EMovementStrategy.Forward];
			this.emovementAction_0 = this._movementActionOnCompleted;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x003F3A68 File Offset: 0x003F1C68
		public void SetMovementStrategy(EMovementStrategy strategy)
		{
			GInterface106 ginterface;
			if (this.dictionary_0.TryGetValue(strategy, out ginterface))
			{
				this.ginterface106_0.MovementCompleted -= this.method_7;
				this.ginterface106_0 = ginterface;
				this.ginterface106_0.MovementCompleted += this.method_7;
			}
		}

		// Token: 0x06005C7A RID: 23674 RVA: 0x001B5FC2 File Offset: 0x001B41C2
		public void method_3()
		{
			this._splineEmitter.StartEmit += this.method_4;
			this._splineEmitter.Stopped += this.method_5;
		}

		// Token: 0x06005C7B RID: 23675 RVA: 0x001B5FF2 File Offset: 0x001B41F2
		public void method_4()
		{
			this.emovementAction_0 = this._movementActionOnCompleted;
			this.ExecuteCurrentStrategy();
		}

		// Token: 0x06005C7C RID: 23676 RVA: 0x001B6006 File Offset: 0x001B4206
		public void method_5()
		{
			this.emovementAction_0 = SplineEmitterPathMover.EMovementAction.Stop;
			this.ResetCurrentStrategy();
		}

		// Token: 0x06005C7D RID: 23677 RVA: 0x003F3ABC File Offset: 0x003F1CBC
		public void ExecuteCurrentStrategy()
		{
			this.method_12();
			float num = UnityEngine.Random.Range(this._startMovementRandomDelayRange.x, this._startMovementRandomDelayRange.y);
			if (num > 0f)
			{
				if (this._fadeEmitter)
				{
					float fadeOutSec = Mathf.Max(0.3f, this._startMovementRandomDelayRange.x);
					this._splineEmitter.FadeOut(fadeOutSec);
				}
				this.ienumerator_0 = this.StartBehaviourTimer(num, new Action(this.method_6));
				return;
			}
			this.method_6();
		}

		// Token: 0x06005C7E RID: 23678 RVA: 0x001B6015 File Offset: 0x001B4215
		public void method_6()
		{
			this.SetMovementSpeed(this._movementSpeed);
			this.ginterface106_0.Execute();
			if (this._fadeEmitter)
			{
				this._splineEmitter.FadeIn(0.3f);
			}
		}

		// Token: 0x06005C7F RID: 23679 RVA: 0x001B6046 File Offset: 0x001B4246
		public void ResetCurrentStrategy()
		{
			this.ginterface106_0.Stop(this._resetPositionOnMovementEnd);
		}

		// Token: 0x06005C80 RID: 23680 RVA: 0x001B6059 File Offset: 0x001B4259
		public void SetMovementSpeed(float durationSec)
		{
			this.ginterface106_0.SetSpeed(durationSec);
		}

		// Token: 0x06005C81 RID: 23681 RVA: 0x003F3B40 File Offset: 0x003F1D40
		public void method_7()
		{
			this.method_12();
			switch (this.emovementAction_0)
			{
			case SplineEmitterPathMover.EMovementAction.Stop:
				this.method_8();
				return;
			case SplineEmitterPathMover.EMovementAction.Continue:
				break;
			case SplineEmitterPathMover.EMovementAction.Repeat:
				this.method_9();
				return;
			case SplineEmitterPathMover.EMovementAction.Reverse:
				this.method_10();
				return;
			default:
				Debug.LogError(string.Format("Can't handle target action: {0}", this.emovementAction_0));
				this.method_8();
				break;
			}
		}

		// Token: 0x06005C82 RID: 23682 RVA: 0x001B6067 File Offset: 0x001B4267
		public void method_8()
		{
			this.ResetCurrentStrategy();
			if (this._fadeEmitter)
			{
				this._splineEmitter.FadeOut(0.3f);
			}
		}

		// Token: 0x06005C83 RID: 23683 RVA: 0x001B6087 File Offset: 0x001B4287
		public void method_9()
		{
			this.ExecuteCurrentStrategy();
		}

		// Token: 0x06005C84 RID: 23684 RVA: 0x003F3BA8 File Offset: 0x003F1DA8
		public void method_10()
		{
			EMovementStrategy movementStrategy = this.ginterface106_0.MovementStrategy;
			if (movementStrategy == EMovementStrategy.Forward)
			{
				this.SetMovementStrategy(EMovementStrategy.Backward);
				this.ExecuteCurrentStrategy();
				return;
			}
			if (movementStrategy != EMovementStrategy.Backward)
			{
				Debug.LogError(string.Format("Movement Strategy : {0} unsupported for action: {1}", this.ginterface106_0.MovementStrategy, this.emovementAction_0));
				this.method_8();
				return;
			}
			this.SetMovementStrategy(EMovementStrategy.Forward);
			this.ExecuteCurrentStrategy();
		}

		// Token: 0x06005C85 RID: 23685 RVA: 0x001B608F File Offset: 0x001B428F
		public void method_11()
		{
			this._splineEmitter.StartEmit -= this.method_4;
			this._splineEmitter.Stopped -= this.method_5;
		}

		// Token: 0x06005C86 RID: 23686 RVA: 0x001B60BF File Offset: 0x001B42BF
		public void method_12()
		{
			this.StopBehaviourTimer(ref this.ienumerator_0);
		}

		// Token: 0x06005C87 RID: 23687 RVA: 0x001B60CD File Offset: 0x001B42CD
		public override void OnDestroy()
		{
			this.method_12();
			this.method_11();
			if (this.ginterface106_0 != null)
			{
				this.ginterface106_0.MovementCompleted -= this.method_7;
				this.ginterface106_0.Stop(false);
			}
			base.OnDestroy();
		}

		// Token: 0x040051E1 RID: 20961
		private const float float_0 = 0.3f;

		// Token: 0x040051E2 RID: 20962
		[SerializeField]
		private EMovementStrategy MovementStrategy;

		// Token: 0x040051E3 RID: 20963
		[SerializeField]
		private SplineEmitterPathMover.EMovementAction _movementActionOnCompleted;

		// Token: 0x040051E4 RID: 20964
		[SerializeField]
		private Vector2 _startMovementRandomDelayRange = new Vector2(0f, 0f);

		// Token: 0x040051E5 RID: 20965
		[SerializeField]
		private float _movementSpeed = 0.5f;

		// Token: 0x040051E6 RID: 20966
		[SerializeField]
		private bool _resetPositionOnMovementEnd;

		// Token: 0x040051E7 RID: 20967
		[SerializeField]
		private bool _fadeEmitter = true;

		// Token: 0x040051E8 RID: 20968
		private readonly Dictionary<EMovementStrategy, GInterface106> dictionary_0 = new Dictionary<EMovementStrategy, GInterface106>();

		// Token: 0x040051E9 RID: 20969
		private GInterface106 ginterface106_0;

		// Token: 0x040051EA RID: 20970
		private SplineEmitterPathMover.EMovementAction emovementAction_0;

		// Token: 0x040051EB RID: 20971
		private float[] float_1;

		// Token: 0x040051EC RID: 20972
		private float float_2;

		// Token: 0x040051ED RID: 20973
		private IEnumerator ienumerator_0;

		// Token: 0x020026D8 RID: 9944
		public enum EMovementAction : byte
		{
			// Token: 0x0400E249 RID: 57929
			Stop,
			// Token: 0x0400E24A RID: 57930
			Continue,
			// Token: 0x0400E24B RID: 57931
			Repeat,
			// Token: 0x0400E24C RID: 57932
			Reverse
		}
	}
}
