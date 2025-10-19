using System;
using System.Collections.Generic;

namespace ChartAndGraph
{
	// Token: 0x02000EF6 RID: 3830
	public interface IInternalGraphData
	{
		// Token: 0x0600773A RID: 30522
		double GetMinValue(int axis, bool dataValue);

		// Token: 0x0600773B RID: 30523
		double GetMaxValue(int axis, bool dataValue);

		// Token: 0x0600773C RID: 30524
		void OnBeforeSerialize();

		// Token: 0x0600773D RID: 30525
		void OnAfterDeserialize();

		// Token: 0x0600773E RID: 30526
		void Update();

		// Token: 0x14000187 RID: 391
		// (add) Token: 0x0600773F RID: 30527
		// (remove) Token: 0x06007740 RID: 30528
		event EventHandler InternalDataChanged;

		// Token: 0x14000188 RID: 392
		// (add) Token: 0x06007741 RID: 30529
		// (remove) Token: 0x06007742 RID: 30530
		event EventHandler InternalRealTimeDataChanged;

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06007743 RID: 30531
		int TotalCategories { get; }

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06007744 RID: 30532
		IEnumerable<GraphData.CategoryData> Categories { get; }
	}
}
