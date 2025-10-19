using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.UI;

namespace FastAnimatorSystem.TestAnimatorEnvironment
{
	// Token: 0x02000CEE RID: 3310
	public class TestAnimatorMover : MonoBehaviour
	{
		// Token: 0x060066B0 RID: 26288 RVA: 0x00424AD0 File Offset: 0x00422CD0
		public void Start()
		{
			QualitySettings.vSyncCount = 0;
			Application.targetFrameRate = this.targetFrameRate;
			this.list_0.Clear();
			foreach (TestAnimatorSkeleton testAnimatorSkeleton in this.skeletons)
			{
				testAnimatorSkeleton.Init();
				this.list_0.Add(testAnimatorSkeleton.Animator);
			}
		}

		// Token: 0x060066B1 RID: 26289 RVA: 0x00424B2C File Offset: 0x00422D2C
		public void Update()
		{
			TestAnimatorSkeleton[] array;
			if (Input.GetKeyDown(KeyCode.R))
			{
				array = this.skeletons;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].transform.position = Vector3.zero;
				}
			}
			float num = this.autoMove ? 1f : 0f;
			float num2 = this.autoMove ? 1f : 0f;
			float value = this.tiltSlider.value;
			float value2 = this.levelSlider.value;
			float value3 = this.aimAngleSlider.value;
			if (Input.GetKey(KeyCode.W))
			{
				num2 = 1f;
			}
			if (Input.GetKey(KeyCode.S))
			{
				num2 = -1f;
			}
			if (Input.GetKey(KeyCode.D))
			{
				num = 1f;
			}
			if (Input.GetKey(KeyCode.A))
			{
				num = -1f;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				value = -5f;
			}
			if (Input.GetKey(KeyCode.E))
			{
				value = 5f;
			}
			if (Input.GetKey(KeyCode.LeftControl))
			{
				value2 = 0f;
			}
			this.bool_1 = Input.GetKey(KeyCode.LeftShift);
			if (Input.GetKeyDown(KeyCode.C))
			{
				this.bool_0 = !this.bool_0;
			}
			if (this.autoProne)
			{
				this.bool_0 = true;
			}
			if (Input.GetKeyDown(KeyCode.P))
			{
				this.bool_2 = !this.bool_2;
			}
			bool flag = Input.GetKey(KeyCode.Space) || this.autoJump;
			bool flag2 = Math.Abs(num) > Mathf.Epsilon || Math.Abs(num2) > Mathf.Epsilon || flag;
			EMovementDirection emovementDirection = GClass2076.ConvertToMovementDirection(new Vector2(-num, num2));
			if (!flag2)
			{
				num = this.float_0;
				num2 = this.float_1;
			}
			foreach (IAnimator animator in this.list_0)
			{
				if (!(animator is FastAnimatorProcessorClass) || !this.autoMove || this.bool_3)
				{
					animator.SetFloat(this.int_0, num);
					animator.SetFloat(this.int_1, num2);
					animator.SetBool(this.int_2, flag2);
					animator.SetBool(this.int_3, flag);
					animator.SetBool(this.int_4, !flag);
					animator.SetFloat(this.int_8, this.speedSlider.value);
					animator.SetInteger(this.int_15, (int)this.firstActionSlider.value);
					animator.SetFloat(this.int_5, value);
					animator.SetFloat(this.int_6, value2);
					animator.SetFloat(this.int_7, value3);
					animator.SetBool(this.int_14, this.bool_1);
					animator.SetFloat(this.int_13, this.autoDeltaRotation ? -87.42857f : this.deltaRotationSlider.value);
					animator.SetBool(this.int_11, this.bool_0);
					animator.SetBool(this.int_12, this.bool_2);
					animator.SetBool(this.int_10, this.thirdPersonParam);
					animator.SetBool("Kick", Input.GetKey(KeyCode.K));
					if (Input.GetKeyDown(KeyCode.L))
					{
						animator.SetBool("KickSucceed", true);
						animator.SetBool("Approached", true);
					}
					animator.SetBool(this.int_17, true);
					if (animator is FastAnimatorProcessorClass)
					{
						animator.SetFloat(this.int_16, 0.1032162f);
					}
					animator.SetFloat(this.int_9, 2f);
					if (emovementDirection > EMovementDirection.None && flag2)
					{
						float value4 = emovementDirection.InvertDirection();
						animator.SetFloat(this.int_9, value4);
					}
				}
			}
			this.bool_3 = this.autoMove;
			array = this.skeletons;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Process(Time.deltaTime);
			}
			this.method_0();
		}

		// Token: 0x060066B2 RID: 26290 RVA: 0x00424F2C File Offset: 0x0042312C
		public void method_0()
		{
			if (!this.showDeltaLog)
			{
				return;
			}
			string text = "delta " + Vector3.Distance(this.skeletons[0].transform.position, this.skeletons[1].transform.position).ToString() + " ";
			bool flag = false;
			foreach (TestAnimatorSkeleton testAnimatorSkeleton in this.skeletons)
			{
				AnimatorStateInfoWrapper currentState = testAnimatorSkeleton.GetCurrentState();
				if (testAnimatorSkeleton.Animator.IsInTransition(0))
				{
					flag = true;
				}
				float num = 0f;
				if (flag)
				{
					num = testAnimatorSkeleton.GetNextState().normalizedTime;
				}
				Vector3 deltaPosition = testAnimatorSkeleton.GetDeltaPosition();
				float deltaTime = Time.deltaTime;
				Quaternion deltaRotation = testAnimatorSkeleton.Animator.deltaRotation;
				new Quaternion(deltaRotation.x / deltaTime, deltaRotation.y / deltaTime, deltaRotation.z / deltaTime, deltaRotation.w / deltaTime);
				text = string.Concat(new string[]
				{
					text,
					" | time ",
					currentState.normalizedTime.ToString(),
					" | nextTime ",
					num.ToString(),
					" | deltaPos ",
					this.method_1(deltaPosition),
					" #### "
				});
			}
			Debug.Log(text);
		}

		// Token: 0x060066B3 RID: 26291 RVA: 0x00425088 File Offset: 0x00423288
		public string method_1(Vector3 vec)
		{
			return string.Concat(new string[]
			{
				"(",
				vec.x.ToString(),
				", ",
				vec.y.ToString(),
				", ",
				vec.z.ToString(),
				") "
			});
		}

		// Token: 0x060066B4 RID: 26292 RVA: 0x004250F0 File Offset: 0x004232F0
		public string method_2(Quaternion vec)
		{
			return string.Concat(new string[]
			{
				"(",
				vec.x.ToString(),
				", ",
				vec.y.ToString(),
				", ",
				vec.z.ToString(),
				", ",
				vec.w.ToString(),
				") "
			});
		}

		// Token: 0x04005A07 RID: 23047
		public TestAnimatorSkeleton[] skeletons;

		// Token: 0x04005A08 RID: 23048
		public Slider aimAngleSlider;

		// Token: 0x04005A09 RID: 23049
		public Slider speedSlider;

		// Token: 0x04005A0A RID: 23050
		public Slider levelSlider;

		// Token: 0x04005A0B RID: 23051
		public Slider tiltSlider;

		// Token: 0x04005A0C RID: 23052
		public Slider deltaRotationSlider;

		// Token: 0x04005A0D RID: 23053
		public Slider firstActionSlider;

		// Token: 0x04005A0E RID: 23054
		public Text frameLabel;

		// Token: 0x04005A0F RID: 23055
		public bool showDeltaLog;

		// Token: 0x04005A10 RID: 23056
		public bool thirdPersonParam = true;

		// Token: 0x04005A11 RID: 23057
		public bool replayRecord;

		// Token: 0x04005A12 RID: 23058
		public bool applyDeltaPositionOnRecord;

		// Token: 0x04005A13 RID: 23059
		public string recordFilePath;

		// Token: 0x04005A14 RID: 23060
		public bool autoMove;

		// Token: 0x04005A15 RID: 23061
		public bool autoProne;

		// Token: 0x04005A16 RID: 23062
		public bool autoDeltaRotation;

		// Token: 0x04005A17 RID: 23063
		public bool autoJump;

		// Token: 0x04005A18 RID: 23064
		public int targetFrameRate;

		// Token: 0x04005A19 RID: 23065
		private readonly int int_0 = Animator.StringToHash("Direct_X");

		// Token: 0x04005A1A RID: 23066
		private readonly int int_1 = Animator.StringToHash("Direct_Y");

		// Token: 0x04005A1B RID: 23067
		private readonly int int_2 = Animator.StringToHash("Inert");

		// Token: 0x04005A1C RID: 23068
		private readonly int int_3 = Animator.StringToHash("IsJumping");

		// Token: 0x04005A1D RID: 23069
		private readonly int int_4 = Animator.StringToHash("Landing");

		// Token: 0x04005A1E RID: 23070
		private readonly int int_5 = Animator.StringToHash("Tilt");

		// Token: 0x04005A1F RID: 23071
		private readonly int int_6 = Animator.StringToHash("Level");

		// Token: 0x04005A20 RID: 23072
		private readonly int int_7 = Animator.StringToHash("Aim_angle");

		// Token: 0x04005A21 RID: 23073
		private readonly int int_8 = Animator.StringToHash("Speed");

		// Token: 0x04005A22 RID: 23074
		private readonly int int_9 = Animator.StringToHash("Direct");

		// Token: 0x04005A23 RID: 23075
		private readonly int int_10 = Animator.StringToHash("ThirdPerson");

		// Token: 0x04005A24 RID: 23076
		private readonly int int_11 = Animator.StringToHash("Prone");

		// Token: 0x04005A25 RID: 23077
		private readonly int int_12 = Animator.StringToHash("ProneReload");

		// Token: 0x04005A26 RID: 23078
		private readonly int int_13 = Animator.StringToHash("DeltaRotation");

		// Token: 0x04005A27 RID: 23079
		private readonly int int_14 = Animator.StringToHash("Sprint");

		// Token: 0x04005A28 RID: 23080
		private readonly int int_15 = Animator.StringToHash("FirstAction");

		// Token: 0x04005A29 RID: 23081
		private readonly int int_16 = Animator.StringToHash("FootStep");

		// Token: 0x04005A2A RID: 23082
		private readonly int int_17 = Animator.StringToHash("FallingDown");

		// Token: 0x04005A2B RID: 23083
		private List<IAnimator> list_0 = new List<IAnimator>();

		// Token: 0x04005A2C RID: 23084
		private float float_0;

		// Token: 0x04005A2D RID: 23085
		private float float_1;

		// Token: 0x04005A2E RID: 23086
		private bool bool_0;

		// Token: 0x04005A2F RID: 23087
		private bool bool_1;

		// Token: 0x04005A30 RID: 23088
		private bool bool_2;

		// Token: 0x04005A31 RID: 23089
		private bool bool_3;

		// Token: 0x04005A32 RID: 23090
		private int int_18;
	}
}
