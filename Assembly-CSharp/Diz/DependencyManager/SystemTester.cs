using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Diz.DependencyManager
{
	// Token: 0x02000EC8 RID: 3784
	public class SystemTester : MonoBehaviour
	{
		// Token: 0x06007483 RID: 29827 RVA: 0x00454040 File Offset: 0x00452240
		public void Start()
		{
			this.testLoadable_0 = GClass870.FindUnityObjectsOfType<TestLoadable>();
			this.System = new DependencyGraphClass<TestLoadable>(this.testLoadable_0, string.Empty, null);
			foreach (TestLoadable l in this.testLoadable_0)
			{
				SystemTester.Class1056 @class = new SystemTester.Class1056();
				@class.systemTester_0 = this;
				@class.l = l;
				@class.l.OnClicked = new Action<TestLoadable>(@class.method_0);
			}
		}

		// Token: 0x06007484 RID: 29828 RVA: 0x004540B4 File Offset: 0x004522B4
		public void Update()
		{
			foreach (TestLoadable testLoadable in this.testLoadable_0)
			{
				testLoadable.SetRefCount(this.System.Nodes[testLoadable.Key].RefCount);
			}
		}

		// Token: 0x04006458 RID: 25688
		public DependencyGraphClass<TestLoadable> System;

		// Token: 0x04006459 RID: 25689
		private TestLoadable[] testLoadable_0;

		// Token: 0x02002862 RID: 10338
		[CompilerGenerated]
		public class Class1056
		{
			// Token: 0x06011FE5 RID: 73701 RVA: 0x0023B8D4 File Offset: 0x00239AD4
			public void method_0(TestLoadable t)
			{
				this.l.AddToken(this.systemTester_0.System.Retain(t.gameObject.name, null));
			}

			// Token: 0x0400E833 RID: 59443
			public TestLoadable l;

			// Token: 0x0400E834 RID: 59444
			public SystemTester systemTester_0;
		}
	}
}
