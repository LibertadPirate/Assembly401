using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000F0D RID: 3853
	public class InfoBox : MonoBehaviour
	{
		// Token: 0x0600780E RID: 30734 RVA: 0x0046057C File Offset: 0x0045E77C
		public void method_0(GraphChartBase.GClass1667 args)
		{
			this.infoText.text = ((args.Magnitude < 0f) ? string.Format("{0} : {1},{2} Clicked", args.Category, args.XString, args.YString) : string.Format("{0} : {1},{2} : Sample Size {3} Clicked", new object[]
			{
				args.Category,
				args.XString,
				args.YString,
				args.Magnitude
			}));
		}

		// Token: 0x0600780F RID: 30735 RVA: 0x004605F8 File Offset: 0x0045E7F8
		public void method_1(GraphChartBase.GClass1667 args)
		{
			this.infoText.text = ((args.Magnitude < 0f) ? string.Format("{0} : {1},{2}", args.Category, args.XString, args.YString) : string.Format("{0} : {1},{2} : Sample Size {3}", new object[]
			{
				args.Category,
				args.XString,
				args.YString,
				args.Magnitude
			}));
		}

		// Token: 0x06007810 RID: 30736 RVA: 0x001C891A File Offset: 0x001C6B1A
		public void method_2()
		{
			this.infoText.text = "";
		}

		// Token: 0x06007811 RID: 30737 RVA: 0x00460674 File Offset: 0x0045E874
		public void HookChartEvents()
		{
			if (this.GraphChart != null)
			{
				foreach (GraphChartBase graphChartBase in this.GraphChart)
				{
					if (!(graphChartBase == null))
					{
						graphChartBase.PointClicked.AddListener(new UnityAction<GraphChartBase.GClass1667>(this.method_0));
						graphChartBase.PointHovered.AddListener(new UnityAction<GraphChartBase.GClass1667>(this.method_1));
						graphChartBase.NonHovered.AddListener(new UnityAction(this.method_2));
					}
				}
			}
		}

		// Token: 0x06007812 RID: 30738 RVA: 0x001C892C File Offset: 0x001C6B2C
		public void Start()
		{
			this.HookChartEvents();
		}

		// Token: 0x040065B5 RID: 26037
		public GraphChartBase[] GraphChart;

		// Token: 0x040065B6 RID: 26038
		public Text infoText;
	}
}
