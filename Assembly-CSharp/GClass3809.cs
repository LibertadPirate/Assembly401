using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02001EE0 RID: 7904
public class GClass3809 : GClass3808
{
	// Token: 0x17002902 RID: 10498
	// (get) Token: 0x0600F32A RID: 62250 RVA: 0x0021B772 File Offset: 0x00219972
	// (set) Token: 0x0600F32B RID: 62251 RVA: 0x0021B77A File Offset: 0x0021997A
	public int SelectedLevel { get; set; }

	// Token: 0x0600F32C RID: 62252 RVA: 0x0021B783 File Offset: 0x00219983
	public GClass3809(Tab[] tabs, Tab initialTab, bool setAsLastSibling = true) : base(tabs, initialTab, setAsLastSibling)
	{
		this.SelectedLevel = Array.IndexOf<Tab>(tabs, initialTab);
	}

	// Token: 0x0600F32D RID: 62253 RVA: 0x005DEBE4 File Offset: 0x005DCDE4
	public void UpdateInteractableTabs(int activeLevel)
	{
		for (int i = 0; i < this.Tab_0.Length; i++)
		{
			this.Tab_0[i].vmethod_0(i <= activeLevel);
		}
	}

	// Token: 0x0600F32E RID: 62254 RVA: 0x005DEC18 File Offset: 0x005DCE18
	public void Show(int level, bool sendCallback = true)
	{
		if (level >= this.Tab_0.Length)
		{
			throw new ArgumentOutOfRangeException("level", "Selected level is not appropriate for current trader");
		}
		Tab tab = this.Tab_0[level];
		base.Show(tab, sendCallback);
	}

	// Token: 0x0600F32F RID: 62255 RVA: 0x0021B79B File Offset: 0x0021999B
	public override void SelectTab(Tab tab, bool sendCallback = true)
	{
		this.SelectedLevel = Array.IndexOf<Tab>(this.Tab_0, tab);
		base.SelectTab(tab, sendCallback);
	}

	// Token: 0x0400BA20 RID: 47648
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x020035D6 RID: 13782
	public abstract class GClass3810
	{
		// Token: 0x06014FBB RID: 85947 RVA: 0x007049D0 File Offset: 0x00702BD0
		public static Tab[] SelectTabs(Tab[] levelTabs, Tab allItemsTab, Tab eliteLevelTab, int eliteLevelIndex)
		{
			GClass3809.GClass3810.Class3077 @class = new GClass3809.GClass3810.Class3077();
			@class.levelTabs = levelTabs;
			@class.eliteLevelIndex = eliteLevelIndex;
			return new Tab[]
			{
				allItemsTab
			}.Concat(@class.method_0()).Concat(new Tab[]
			{
				eliteLevelTab
			}).ToArray<Tab>();
		}

		// Token: 0x02003AD6 RID: 15062
		[CompilerGenerated]
		public class Class3077
		{
			// Token: 0x060161F1 RID: 90609 RVA: 0x00269D20 File Offset: 0x00267F20
			public IEnumerable<Tab> method_0()
			{
				GClass3809.GClass3810.Class3077.Class3078 @class = new GClass3809.GClass3810.Class3077.Class3078(-2);
				@class.class3077_0 = this;
				return @class;
			}

			// Token: 0x04012C9F RID: 76959
			public Tab[] levelTabs;

			// Token: 0x04012CA0 RID: 76960
			public int eliteLevelIndex;

			// Token: 0x02003B1F RID: 15135
			public class Class3078 : IEnumerable<Tab>, IEnumerable, IEnumerator<Tab>, IEnumerator, IDisposable
			{
				// Token: 0x06016284 RID: 90756 RVA: 0x0026A3E3 File Offset: 0x002685E3
				[DebuggerHidden]
				public Class3078(int int_3)
				{
					this.Int_0 = int_3;
					this.Int_1 = Environment.CurrentManagedThreadId;
				}

				// Token: 0x06016285 RID: 90757 RVA: 0x0026A3FD File Offset: 0x002685FD
				[DebuggerHidden]
				public void Dispose()
				{
				}

				// Token: 0x06016286 RID: 90758 RVA: 0x0073F0E0 File Offset: 0x0073D2E0
				public bool MoveNext()
				{
					int int_ = this.Int_0;
					GClass3809.GClass3810.Class3077 @class = this.class3077_0;
					if (int_ == 0)
					{
						this.Int_0 = -1;
						this.Int_2 = 0;
						goto IL_70;
					}
					if (int_ != 1)
					{
						return false;
					}
					this.Int_0 = -1;
					IL_5E:
					int int_2 = this.Int_2;
					this.Int_2 = int_2 + 1;
					IL_70:
					if (this.Int_2 >= @class.levelTabs.Length)
					{
						return false;
					}
					Tab tab = @class.levelTabs[this.Int_2];
					bool flag = this.Int_2 < @class.eliteLevelIndex - 1;
					tab.gameObject.SetActive(flag);
					if (!flag)
					{
						goto IL_5E;
					}
					this.Tab_0 = tab;
					this.Int_0 = 1;
					return true;
				}

				// Token: 0x17003596 RID: 13718
				// (get) Token: 0x06016287 RID: 90759 RVA: 0x0026A3FF File Offset: 0x002685FF
				public Tab Current
				{
					[DebuggerHidden]
					get
					{
						return this.Tab_0;
					}
				}

				// Token: 0x06016288 RID: 90760 RVA: 0x0026A407 File Offset: 0x00268607
				[DebuggerHidden]
				public void Reset()
				{
					throw new NotSupportedException();
				}

				// Token: 0x17003597 RID: 13719
				// (get) Token: 0x06016289 RID: 90761 RVA: 0x0026A40E File Offset: 0x0026860E
				public object Current
				{
					[DebuggerHidden]
					get
					{
						return this.Tab_0;
					}
				}

				// Token: 0x0601628A RID: 90762 RVA: 0x0073F180 File Offset: 0x0073D380
				[DebuggerHidden]
				public IEnumerator<Tab> GetEnumerator()
				{
					GClass3809.GClass3810.Class3077.Class3078 @class;
					if (this.Int_0 == -2 && this.Int_1 == Environment.CurrentManagedThreadId)
					{
						this.Int_0 = 0;
						@class = this;
					}
					else
					{
						@class = new GClass3809.GClass3810.Class3077.Class3078(0);
						@class.class3077_0 = this.class3077_0;
					}
					return @class;
				}

				// Token: 0x0601628B RID: 90763 RVA: 0x0026A416 File Offset: 0x00268616
				[DebuggerHidden]
				public IEnumerator GetEnumerator_1()
				{
					return this.GetEnumerator();
				}

				// Token: 0x04012DE0 RID: 77280
				[NonSerialized]
				public int Int_0;

				// Token: 0x04012DE1 RID: 77281
				[NonSerialized]
				public Tab Tab_0;

				// Token: 0x04012DE2 RID: 77282
				[NonSerialized]
				public int Int_1;

				// Token: 0x04012DE3 RID: 77283
				public GClass3809.GClass3810.Class3077 class3077_0;

				// Token: 0x04012DE4 RID: 77284
				[NonSerialized]
				public int Int_2;
			}
		}
	}
}
