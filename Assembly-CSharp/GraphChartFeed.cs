using System;
using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;

// Token: 0x020000CC RID: 204
public class GraphChartFeed : MonoBehaviour
{
	// Token: 0x06000540 RID: 1344 RVA: 0x0027C7D8 File Offset: 0x0027A9D8
	public void Awake()
	{
		List<GClass1434> list = new List<GClass1434>();
		for (int i = 0; i < 100; i++)
		{
			GClass1434 item = new GClass1434
			{
				expired = UnityEngine.Random.Range(0, 20),
				sold = UnityEngine.Random.Range(20, 50),
				placed = UnityEngine.Random.Range(50, 100)
			};
			list.Add(item);
		}
		this.Show(list.ToArray());
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x0027C840 File Offset: 0x0027AA40
	public void Show(GClass1434[] entities)
	{
		this._graphChart.DataSource.StartBatch();
		this._graphChart.DataSource.ClearAndMakeBezierCurve("Placed");
		this._graphChart.DataSource.ClearAndMakeBezierCurve("Sold");
		this._graphChart.DataSource.ClearAndMakeBezierCurve("Expired");
		this._graphChart.DataSource.SetCurveInitialPoint("Placed", 0.0, (double)entities[0].placed, -1.0);
		this._graphChart.DataSource.SetCurveInitialPoint("Sold", 0.0, (double)entities[0].sold, -1.0);
		this._graphChart.DataSource.SetCurveInitialPoint("Expired", 0.0, (double)entities[0].expired, -1.0);
		for (int i = 1; i < entities.Length; i++)
		{
			GClass1434 gclass = entities[i];
			gclass.date = (double)i;
			Debug.Log(string.Concat(new string[]
			{
				"Expired: ",
				gclass.expired.ToString(),
				", sold: ",
				gclass.sold.ToString(),
				", placed: ",
				gclass.placed.ToString(),
				", date: ",
				gclass.date.ToString()
			}));
			this._graphChart.DataSource.AddLinearCurveToCategory("Placed", new GStruct158(gclass.date, (double)gclass.placed), -1.0);
			this._graphChart.DataSource.AddLinearCurveToCategory("Sold", new GStruct158(gclass.date, (double)gclass.sold), -1.0);
			this._graphChart.DataSource.AddLinearCurveToCategory("Expired", new GStruct158(gclass.date, (double)gclass.expired), -1.0);
		}
		this._graphChart.DataSource.EndBatch();
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x0027CA54 File Offset: 0x0027AC54
	public DateTime method_0()
	{
		DateTime d = new DateTime(1995, 1, 1);
		int days = (DateTime.Today - d).Days;
		return d.AddDays((double)UnityEngine.Random.Range(DateTime.Today.Day, days));
	}

	// Token: 0x040004A8 RID: 1192
	[SerializeField]
	private GraphChartBase _graphChart;
}
