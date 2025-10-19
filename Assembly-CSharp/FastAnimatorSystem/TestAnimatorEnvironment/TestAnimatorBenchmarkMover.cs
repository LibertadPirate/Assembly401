using System;
using System.Collections.Generic;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment
{
	// Token: 0x02000CED RID: 3309
	public class TestAnimatorBenchmarkMover : MonoBehaviour
	{
		// Token: 0x060066AD RID: 26285 RVA: 0x004247A4 File Offset: 0x004229A4
		public void Update()
		{
			float value = 0f;
			float value2 = 0f;
			if (Input.GetKey(KeyCode.W))
			{
				value2 = 1f;
			}
			if (Input.GetKey(KeyCode.S))
			{
				value2 = -1f;
			}
			if (Input.GetKey(KeyCode.D))
			{
				value = 1f;
			}
			if (Input.GetKey(KeyCode.A))
			{
				value = -1f;
			}
			if (Input.GetKeyDown(KeyCode.F1))
			{
				this.method_0(this.spawnCount, this.origSkeletonPrefab);
			}
			else if (Input.GetKeyDown(KeyCode.F2))
			{
				this.method_0(this.spawnCount, this.fastSkeletonPrefab);
			}
			if (Input.GetKeyDown(KeyCode.R))
			{
				foreach (TestAnimatorSkeleton testAnimatorSkeleton in this.list_1)
				{
					testAnimatorSkeleton.transform.position = Vector3.zero;
				}
			}
			bool key = Input.GetKey(KeyCode.Space);
			bool value3;
			if (!(value3 = (Math.Abs(value) > Mathf.Epsilon || Math.Abs(value2) > Mathf.Epsilon || key)))
			{
				value = this.float_0;
				value2 = this.float_1;
			}
			foreach (IAnimator animator in this.list_0)
			{
				animator.SetFloat(this.int_0, value);
				animator.SetFloat(this.int_1, value2);
				animator.SetBool(this.int_2, value3);
				animator.SetBool(this.int_3, key);
			}
			foreach (TestAnimatorSkeleton testAnimatorSkeleton2 in this.list_1)
			{
				testAnimatorSkeleton2.Process(Time.deltaTime);
			}
			this.float_0 = value;
			this.float_1 = value2;
		}

		// Token: 0x060066AE RID: 26286 RVA: 0x0042498C File Offset: 0x00422B8C
		public void method_0(int count, TestAnimatorSkeleton skeletonPrefab)
		{
			foreach (TestAnimatorSkeleton testAnimatorSkeleton in this.list_1)
			{
				UnityEngine.Object.Destroy(testAnimatorSkeleton.gameObject);
			}
			this.list_1.Clear();
			this.list_0.Clear();
			for (int i = 0; i < count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(skeletonPrefab.gameObject);
				TestAnimatorSkeleton component = gameObject.GetComponent<TestAnimatorSkeleton>();
				this.list_1.Add(component);
				gameObject.SetActive(true);
				component.Init();
				this.list_0.Add(component.Animator);
			}
			base.StopAllCoroutines();
		}

		// Token: 0x040059F9 RID: 23033
		public TestAnimatorSkeleton fastSkeletonPrefab;

		// Token: 0x040059FA RID: 23034
		public TestAnimatorSkeleton origSkeletonPrefab;

		// Token: 0x040059FB RID: 23035
		public float speed = 1.5f;

		// Token: 0x040059FC RID: 23036
		public float deltaTreshhold = 0.1f;

		// Token: 0x040059FD RID: 23037
		public float actualDelta;

		// Token: 0x040059FE RID: 23038
		public int spawnCount = 60;

		// Token: 0x040059FF RID: 23039
		private int int_0 = Animator.StringToHash("Direct_X");

		// Token: 0x04005A00 RID: 23040
		private int int_1 = Animator.StringToHash("Direct_Y");

		// Token: 0x04005A01 RID: 23041
		private int int_2 = Animator.StringToHash("Inert");

		// Token: 0x04005A02 RID: 23042
		private int int_3 = Animator.StringToHash("IsJumping");

		// Token: 0x04005A03 RID: 23043
		private List<IAnimator> list_0 = new List<IAnimator>();

		// Token: 0x04005A04 RID: 23044
		private List<TestAnimatorSkeleton> list_1 = new List<TestAnimatorSkeleton>();

		// Token: 0x04005A05 RID: 23045
		private float float_0;

		// Token: 0x04005A06 RID: 23046
		private float float_1;
	}
}
