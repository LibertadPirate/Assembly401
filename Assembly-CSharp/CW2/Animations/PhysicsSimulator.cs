using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CW2.Animations
{
	// Token: 0x020009EF RID: 2543
	public class PhysicsSimulator : MonoBehaviour
	{
		// Token: 0x060052E6 RID: 21222 RVA: 0x003D68C0 File Offset: 0x003D4AC0
		[ContextMenu("Awake")]
		public void Awake()
		{
			PhysicsSimulator.RandomDevice[] randomDevices = this.RandomDevices;
			for (int i = 0; i < randomDevices.Length; i++)
			{
				randomDevices[i].Initialize();
			}
			PhysicsSimulator.CurveDevice[] curveDevices = this.CurveDevices;
			for (int i = 0; i < curveDevices.Length; i++)
			{
				curveDevices[i].Initialize();
			}
			PhysicsSimulator.InputDevice[] inputDevices = this.InputDevices;
			for (int i = 0; i < inputDevices.Length; i++)
			{
				inputDevices[i].Initialize();
			}
			foreach (KeyValuePair<string, PhysicsSimulator.ScriptValueDevice> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.Initialize();
			}
			PhysicsSimulator.UnityValueDevice[] unityValueDevices = this.UnityValueDevices;
			for (int i = 0; i < unityValueDevices.Length; i++)
			{
				unityValueDevices[i].Initialize();
			}
			foreach (PhysicsSimulator.ScriptValueDevice scriptValueDevice in this.ScriptValueDevices)
			{
				this.dictionary_0.Add(scriptValueDevice.ValueName, scriptValueDevice);
			}
			this.Position = (this.PositionSpring.Zero = base.transform.localPosition - this.Pivot);
			this.Rotation = (this.RotationSpring.Zero = base.transform.localEulerAngles);
			this.PositionVelocity = Vector3.zero;
			this.RotationVelocity = Vector3.zero;
		}

		// Token: 0x060052E7 RID: 21223 RVA: 0x003D6A28 File Offset: 0x003D4C28
		public void Add(string name, float value)
		{
			PhysicsSimulator.ScriptValueDevice scriptValueDevice;
			if (this.dictionary_0.TryGetValue(name, out scriptValueDevice))
			{
				scriptValueDevice.Add(this, value);
			}
		}

		// Token: 0x060052E8 RID: 21224 RVA: 0x003D6A50 File Offset: 0x003D4C50
		public void FixedUpdate()
		{
			PhysicsSimulator.RandomDevice[] randomDevices = this.RandomDevices;
			for (int i = 0; i < randomDevices.Length; i++)
			{
				randomDevices[i].Process(this);
			}
			PhysicsSimulator.CurveDevice[] curveDevices = this.CurveDevices;
			for (int i = 0; i < curveDevices.Length; i++)
			{
				curveDevices[i].Process(this);
			}
			PhysicsSimulator.InputDevice[] inputDevices = this.InputDevices;
			for (int i = 0; i < inputDevices.Length; i++)
			{
				inputDevices[i].Process(this);
			}
			PhysicsSimulator.UnityValueDevice[] unityValueDevices = this.UnityValueDevices;
			for (int i = 0; i < unityValueDevices.Length; i++)
			{
				unityValueDevices[i].Process(this);
			}
			this.PositionSpring.FixedUpdate(ref this.PositionVelocity, ref this.Position);
			this.RotationSpring.FixedUpdate(ref this.RotationVelocity, ref this.Rotation);
			Quaternion quaternion = Quaternion.Euler(this.Rotation);
			base.transform.localPosition = this.Position + quaternion * this.Pivot;
			base.transform.localRotation = quaternion;
		}

		// Token: 0x0400497B RID: 18811
		public Vector3 Pivot;

		// Token: 0x0400497C RID: 18812
		public PhysicsSimulator.Spring PositionSpring;

		// Token: 0x0400497D RID: 18813
		public PhysicsSimulator.Spring RotationSpring;

		// Token: 0x0400497E RID: 18814
		public PhysicsSimulator.RandomDevice[] RandomDevices;

		// Token: 0x0400497F RID: 18815
		public PhysicsSimulator.CurveDevice[] CurveDevices;

		// Token: 0x04004980 RID: 18816
		public PhysicsSimulator.InputDevice[] InputDevices;

		// Token: 0x04004981 RID: 18817
		public PhysicsSimulator.ScriptValueDevice[] ScriptValueDevices;

		// Token: 0x04004982 RID: 18818
		public PhysicsSimulator.UnityValueDevice[] UnityValueDevices;

		// Token: 0x04004983 RID: 18819
		[HideInInspector]
		public Vector3 Position;

		// Token: 0x04004984 RID: 18820
		[HideInInspector]
		public Vector3 PositionVelocity;

		// Token: 0x04004985 RID: 18821
		[HideInInspector]
		public Vector3 Rotation;

		// Token: 0x04004986 RID: 18822
		[HideInInspector]
		public Vector3 RotationVelocity;

		// Token: 0x04004987 RID: 18823
		private Dictionary<string, PhysicsSimulator.ScriptValueDevice> dictionary_0 = new Dictionary<string, PhysicsSimulator.ScriptValueDevice>();

		// Token: 0x02002641 RID: 9793
		[Serializable]
		public class RandomDevice
		{
			// Token: 0x06011903 RID: 71939 RVA: 0x00236C4D File Offset: 0x00234E4D
			public void Initialize()
			{
				if (this.RandomTimeShift)
				{
					this.TimeShift = UnityEngine.Random.value * 300f;
				}
				this.RndSeed = UnityEngine.Random.value * 10f;
				this.ValueConfiguration.Initialize();
			}

			// Token: 0x06011904 RID: 71940 RVA: 0x006685C0 File Offset: 0x006667C0
			public void Process(PhysicsSimulator physicsSimulator)
			{
				float num = (Mathf.PerlinNoise(this.TimeShift + Time.time * this.Frequency, this.RndSeed) - 0.5f) * this.Intensity;
				if (this.SmoothStart)
				{
					if (this.StartT < 0f)
					{
						this.StartT = Time.time + 3f;
					}
					float num2 = (Time.time - this.StartT) * 0.33333334f;
					if (num2 > 3f)
					{
						this.SmoothStart = false;
						this.StartT = -1f;
					}
					else
					{
						num *= num2;
					}
				}
				this.ValueConfiguration.Process(physicsSimulator, num + this.IntensityShift);
			}

			// Token: 0x0400DFE8 RID: 57320
			public float Frequency = 1f;

			// Token: 0x0400DFE9 RID: 57321
			public float Intensity = 1f;

			// Token: 0x0400DFEA RID: 57322
			public float IntensityShift;

			// Token: 0x0400DFEB RID: 57323
			public float TimeShift;

			// Token: 0x0400DFEC RID: 57324
			public bool RandomTimeShift;

			// Token: 0x0400DFED RID: 57325
			public bool SmoothStart;

			// Token: 0x0400DFEE RID: 57326
			public PhysicsSimulator.Val ValueConfiguration;

			// Token: 0x0400DFEF RID: 57327
			[NonSerialized]
			public float RndSeed;

			// Token: 0x0400DFF0 RID: 57328
			[NonSerialized]
			public float StartT;
		}

		// Token: 0x02002642 RID: 9794
		[Serializable]
		public class CurveDevice
		{
			// Token: 0x06011906 RID: 71942 RVA: 0x00236CA2 File Offset: 0x00234EA2
			public void Initialize()
			{
				this.ValueConfiguration.Initialize();
			}

			// Token: 0x06011907 RID: 71943 RVA: 0x00668668 File Offset: 0x00666868
			public void Process(PhysicsSimulator physicsSimulator)
			{
				float time = this.TimeShift + Time.time * this.Frequency;
				float val = this.IntensityShift + this.Curve.Evaluate(time) * this.Intensity;
				this.ValueConfiguration.Process(physicsSimulator, val);
			}

			// Token: 0x0400DFF1 RID: 57329
			public AnimationCurve Curve;

			// Token: 0x0400DFF2 RID: 57330
			public float Frequency = 1f;

			// Token: 0x0400DFF3 RID: 57331
			public float Intensity = 1f;

			// Token: 0x0400DFF4 RID: 57332
			public float TimeShift;

			// Token: 0x0400DFF5 RID: 57333
			public float IntensityShift;

			// Token: 0x0400DFF6 RID: 57334
			public PhysicsSimulator.Val ValueConfiguration;
		}

		// Token: 0x02002643 RID: 9795
		[Serializable]
		public class InputDevice
		{
			// Token: 0x06011909 RID: 71945 RVA: 0x00236CCD File Offset: 0x00234ECD
			public void Initialize()
			{
				this.ValueConfiguration.Initialize();
			}

			// Token: 0x0601190A RID: 71946 RVA: 0x006686B4 File Offset: 0x006668B4
			public void Process(PhysicsSimulator physicsSimulator)
			{
				float val = this.IntensityShift + Input.GetAxis(this.AxisName) * this.Intensity;
				this.ValueConfiguration.Process(physicsSimulator, val);
			}

			// Token: 0x0400DFF7 RID: 57335
			public string AxisName;

			// Token: 0x0400DFF8 RID: 57336
			public float Intensity = 1f;

			// Token: 0x0400DFF9 RID: 57337
			public float IntensityShift;

			// Token: 0x0400DFFA RID: 57338
			public PhysicsSimulator.Val ValueConfiguration;
		}

		// Token: 0x02002644 RID: 9796
		[Serializable]
		public class ScriptValueDevice
		{
			// Token: 0x0601190C RID: 71948 RVA: 0x00236CED File Offset: 0x00234EED
			public void Initialize()
			{
				this.ValueConfiguration.Initialize();
			}

			// Token: 0x0601190D RID: 71949 RVA: 0x00236CFA File Offset: 0x00234EFA
			public void Add(PhysicsSimulator physicsSimulator, float value)
			{
				value = this.IntensityShift + value * this.Intensity;
				this.ValueConfiguration.Process(physicsSimulator, value);
			}

			// Token: 0x0400DFFB RID: 57339
			public string ValueName;

			// Token: 0x0400DFFC RID: 57340
			public float Intensity = 1f;

			// Token: 0x0400DFFD RID: 57341
			public float IntensityShift;

			// Token: 0x0400DFFE RID: 57342
			public PhysicsSimulator.Val ValueConfiguration;
		}

		// Token: 0x02002645 RID: 9797
		[Serializable]
		public class UnityValueDevice
		{
			// Token: 0x0601190F RID: 71951 RVA: 0x00236D2F File Offset: 0x00234F2F
			public void Initialize()
			{
				this.ValueConfiguration.Initialize();
			}

			// Token: 0x06011910 RID: 71952 RVA: 0x00236D3C File Offset: 0x00234F3C
			static UnityValueDevice()
			{
				PhysicsSimulator.UnityValueDevice.Values[0] = new Func<float>(PhysicsSimulator.UnityValueDevice.Class740.class740_0.method_0);
				PhysicsSimulator.UnityValueDevice.Values[1] = new Func<float>(PhysicsSimulator.UnityValueDevice.Class740.class740_0.method_1);
			}

			// Token: 0x06011911 RID: 71953 RVA: 0x006686E8 File Offset: 0x006668E8
			public void Process(PhysicsSimulator physicsSimulator)
			{
				float val = this.IntensityShift + PhysicsSimulator.UnityValueDevice.Values[(int)this.ValueType]() * this.Intensity;
				this.ValueConfiguration.Process(physicsSimulator, val);
			}

			// Token: 0x0400DFFF RID: 57343
			public PhysicsSimulator.UnityValueDevice.Values ValueType;

			// Token: 0x0400E000 RID: 57344
			public float Intensity = 1f;

			// Token: 0x0400E001 RID: 57345
			public float IntensityShift;

			// Token: 0x0400E002 RID: 57346
			public PhysicsSimulator.Val ValueConfiguration;

			// Token: 0x0400E003 RID: 57347
			[NonSerialized]
			public static Func<float>[] Values = new Func<float>[2];

			// Token: 0x02003954 RID: 14676
			public enum Values
			{
				// Token: 0x04012723 RID: 75555
				MousePosX,
				// Token: 0x04012724 RID: 75556
				MousePosY
			}

			// Token: 0x02003955 RID: 14677
			[CompilerGenerated]
			[Serializable]
			public class Class740
			{
				// Token: 0x06015A58 RID: 88664 RVA: 0x00263AF8 File Offset: 0x00261CF8
				public float method_0()
				{
					return Mathf.Clamp01(Input.mousePosition.x / (float)Screen.width) * 2f - 1f;
				}

				// Token: 0x06015A59 RID: 88665 RVA: 0x00263B1C File Offset: 0x00261D1C
				public float method_1()
				{
					return Mathf.Clamp01(Input.mousePosition.y / (float)Screen.height) * 2f - 1f;
				}

				// Token: 0x04012725 RID: 75557
				public static readonly PhysicsSimulator.UnityValueDevice.Class740 class740_0 = new PhysicsSimulator.UnityValueDevice.Class740();
			}
		}

		// Token: 0x02002646 RID: 9798
		[Serializable]
		public class Spring
		{
			// Token: 0x06011913 RID: 71955 RVA: 0x00668724 File Offset: 0x00666924
			public void FixedUpdate(ref Vector3 velocity, ref Vector3 current)
			{
				velocity += (this.Zero - current) * this.ReturnSpeed;
				velocity *= this.Damping;
				velocity = PhysicsSimulator.Spring.smethod_0(velocity, this.VelocityMax);
				current += velocity;
				current = Vector3.Min(Vector3.Max(current, this.Min), this.Max);
			}

			// Token: 0x06011914 RID: 71956 RVA: 0x006687C8 File Offset: 0x006669C8
			public static Vector3 smethod_0(Vector3 vec, float limit)
			{
				if (vec.x > limit)
				{
					vec.x = limit;
				}
				if (vec.y > limit)
				{
					vec.y = limit;
				}
				if (vec.z > limit)
				{
					vec.z = limit;
				}
				if (vec.x < -limit)
				{
					vec.x = -limit;
				}
				if (vec.y < -limit)
				{
					vec.y = -limit;
				}
				if (vec.z < -limit)
				{
					vec.z = -limit;
				}
				return vec;
			}

			// Token: 0x0400E004 RID: 57348
			[HideInInspector]
			public Vector3 Zero;

			// Token: 0x0400E005 RID: 57349
			public float ReturnSpeed = 1f;

			// Token: 0x0400E006 RID: 57350
			public float Damping = 0.1f;

			// Token: 0x0400E007 RID: 57351
			public Vector3 Min = new Vector3(-180f, -180f, -180f);

			// Token: 0x0400E008 RID: 57352
			public Vector3 Max = new Vector3(180f, 180f, 180f);

			// Token: 0x0400E009 RID: 57353
			public float VelocityMax = 10f;
		}

		// Token: 0x02002647 RID: 9799
		[Serializable]
		public class Val
		{
			// Token: 0x06011916 RID: 71958 RVA: 0x006688AC File Offset: 0x00666AAC
			static Val()
			{
				PhysicsSimulator.Val.Operations[0] = new Func<float, float, float>(PhysicsSimulator.Val.Class741.class741_0.method_0);
				PhysicsSimulator.Val.Operations[1] = new Func<float, float, float>(PhysicsSimulator.Val.Class741.class741_0.method_1);
				PhysicsSimulator.Val.Operations[2] = new Func<float, float, float>(PhysicsSimulator.Val.Class741.class741_0.method_2);
				PhysicsSimulator.Val.Operations[3] = new Func<float, float, float>(PhysicsSimulator.Val.Class741.class741_0.method_3);
				PhysicsSimulator.Val.Operations[4] = new Func<float, float, float>(Mathf.Min);
				PhysicsSimulator.Val.Operations[5] = new Func<float, float, float>(Mathf.Max);
				PhysicsSimulator.Val.TargetGets = new Func<PhysicsSimulator, Vector3>[4];
				PhysicsSimulator.Val.TargetGets[0] = new Func<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_4);
				PhysicsSimulator.Val.TargetGets[1] = new Func<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_5);
				PhysicsSimulator.Val.TargetGets[2] = new Func<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_6);
				PhysicsSimulator.Val.TargetGets[3] = new Func<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_7);
				PhysicsSimulator.Val.TargetSets = new Action<PhysicsSimulator, Vector3>[4];
				PhysicsSimulator.Val.TargetSets[0] = new Action<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_8);
				PhysicsSimulator.Val.TargetSets[1] = new Action<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_9);
				PhysicsSimulator.Val.TargetSets[2] = new Action<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_10);
				PhysicsSimulator.Val.TargetSets[3] = new Action<PhysicsSimulator, Vector3>(PhysicsSimulator.Val.Class741.class741_0.method_11);
			}

			// Token: 0x06011917 RID: 71959 RVA: 0x00668A14 File Offset: 0x00666C14
			public void Initialize()
			{
				this.Component_1 = (int)this.Component;
				this.Operation_1 = PhysicsSimulator.Val.Operations[(int)this.Operation];
				this.TargetGet = PhysicsSimulator.Val.TargetGets[(int)this.Target];
				this.TargetSet = PhysicsSimulator.Val.TargetSets[(int)this.Target];
			}

			// Token: 0x06011918 RID: 71960 RVA: 0x00668A64 File Offset: 0x00666C64
			public void Process(PhysicsSimulator physicsSimulator, float val)
			{
				Vector3 arg = this.TargetGet(physicsSimulator);
				arg[this.Component_1] = this.Operation_1(arg[this.Component_1], val);
				this.TargetSet(physicsSimulator, arg);
			}

			// Token: 0x0400E00A RID: 57354
			public PhysicsSimulator.Val.TargetType Target;

			// Token: 0x0400E00B RID: 57355
			public PhysicsSimulator.Val.OperationType Operation;

			// Token: 0x0400E00C RID: 57356
			public PhysicsSimulator.Val.ComponentType Component;

			// Token: 0x0400E00D RID: 57357
			[NonSerialized]
			public Func<float, float, float> Operation_1;

			// Token: 0x0400E00E RID: 57358
			[NonSerialized]
			public Func<PhysicsSimulator, Vector3> TargetGet;

			// Token: 0x0400E00F RID: 57359
			[NonSerialized]
			public Action<PhysicsSimulator, Vector3> TargetSet;

			// Token: 0x0400E010 RID: 57360
			[NonSerialized]
			public int Component_1;

			// Token: 0x0400E011 RID: 57361
			[NonSerialized]
			public static Func<float, float, float>[] Operations = new Func<float, float, float>[6];

			// Token: 0x0400E012 RID: 57362
			[NonSerialized]
			public static Func<PhysicsSimulator, Vector3>[] TargetGets;

			// Token: 0x0400E013 RID: 57363
			[NonSerialized]
			public static Action<PhysicsSimulator, Vector3>[] TargetSets;

			// Token: 0x02003956 RID: 14678
			public enum TargetType
			{
				// Token: 0x04012727 RID: 75559
				Position,
				// Token: 0x04012728 RID: 75560
				PositionVelocity,
				// Token: 0x04012729 RID: 75561
				Rotation,
				// Token: 0x0401272A RID: 75562
				RotationVelocity
			}

			// Token: 0x02003957 RID: 14679
			public enum ComponentType
			{
				// Token: 0x0401272C RID: 75564
				X,
				// Token: 0x0401272D RID: 75565
				Y,
				// Token: 0x0401272E RID: 75566
				Z
			}

			// Token: 0x02003958 RID: 14680
			public enum OperationType
			{
				// Token: 0x04012730 RID: 75568
				Set,
				// Token: 0x04012731 RID: 75569
				Add,
				// Token: 0x04012732 RID: 75570
				Mult,
				// Token: 0x04012733 RID: 75571
				Clamp,
				// Token: 0x04012734 RID: 75572
				Min,
				// Token: 0x04012735 RID: 75573
				Max
			}

			// Token: 0x02003959 RID: 14681
			[CompilerGenerated]
			[Serializable]
			public class Class741
			{
				// Token: 0x06015A5C RID: 88668 RVA: 0x00263B54 File Offset: 0x00261D54
				public float method_0(float f, float f1)
				{
					return f1;
				}

				// Token: 0x06015A5D RID: 88669 RVA: 0x00263B57 File Offset: 0x00261D57
				public float method_1(float f, float f1)
				{
					return f + f1;
				}

				// Token: 0x06015A5E RID: 88670 RVA: 0x00263B5C File Offset: 0x00261D5C
				public float method_2(float f, float f1)
				{
					return f * f1;
				}

				// Token: 0x06015A5F RID: 88671 RVA: 0x00263B61 File Offset: 0x00261D61
				public float method_3(float f, float f1)
				{
					return Mathf.Clamp(f, -f1, f1);
				}

				// Token: 0x06015A60 RID: 88672 RVA: 0x00263B6C File Offset: 0x00261D6C
				public Vector3 method_4(PhysicsSimulator s)
				{
					return s.Position;
				}

				// Token: 0x06015A61 RID: 88673 RVA: 0x00263B74 File Offset: 0x00261D74
				public Vector3 method_5(PhysicsSimulator s)
				{
					return s.PositionVelocity;
				}

				// Token: 0x06015A62 RID: 88674 RVA: 0x00263B7C File Offset: 0x00261D7C
				public Vector3 method_6(PhysicsSimulator s)
				{
					return s.Rotation;
				}

				// Token: 0x06015A63 RID: 88675 RVA: 0x00263B84 File Offset: 0x00261D84
				public Vector3 method_7(PhysicsSimulator s)
				{
					return s.RotationVelocity;
				}

				// Token: 0x06015A64 RID: 88676 RVA: 0x00263B8C File Offset: 0x00261D8C
				public void method_8(PhysicsSimulator s, Vector3 v)
				{
					s.Position = v;
				}

				// Token: 0x06015A65 RID: 88677 RVA: 0x00263B95 File Offset: 0x00261D95
				public void method_9(PhysicsSimulator s, Vector3 v)
				{
					s.PositionVelocity = v;
				}

				// Token: 0x06015A66 RID: 88678 RVA: 0x00263B9E File Offset: 0x00261D9E
				public void method_10(PhysicsSimulator s, Vector3 v)
				{
					s.Rotation = v;
				}

				// Token: 0x06015A67 RID: 88679 RVA: 0x00263BA7 File Offset: 0x00261DA7
				public void method_11(PhysicsSimulator s, Vector3 v)
				{
					s.RotationVelocity = v;
				}

				// Token: 0x04012736 RID: 75574
				public static readonly PhysicsSimulator.Val.Class741 class741_0 = new PhysicsSimulator.Val.Class741();
			}
		}
	}
}
