using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B5F RID: 7007
	[Serializable]
	public class PathDestination : PathPartBase
	{
		// Token: 0x0600D519 RID: 54553 RVA: 0x00573E74 File Offset: 0x00572074
		public void ConnectPathSplines()
		{
			this.FindPaths();
			for (int i = 0; i < this.connectedPaths.Count; i++)
			{
				this.connectedPaths[i].Connect2(base.transform.position);
			}
			for (int j = 0; j < this.frontReverseData.reverseParts.Count - 1; j++)
			{
				PathSpline spline = this.frontReverseData.reverseParts[j].spline;
				PathSpline spline2 = this.frontReverseData.reverseParts[j + 1].spline;
				Vector3 position = spline2.spline.Points[0];
				Vector3 destinationPos = spline2.spline.transform.TransformPoint(position);
				spline.Connect2(destinationPos);
			}
			for (int k = 0; k < this.backReverseData.reverseParts.Count - 1; k++)
			{
				PathSpline spline3 = this.backReverseData.reverseParts[k].spline;
				PathSpline spline4 = this.backReverseData.reverseParts[k + 1].spline;
				Vector3 position2 = spline4.spline.Points[0];
				Vector3 destinationPos2 = spline4.spline.transform.TransformPoint(position2);
				spline3.Connect2(destinationPos2);
			}
		}

		// Token: 0x0600D51A RID: 54554 RVA: 0x00573FAC File Offset: 0x005721AC
		public void FindPaths()
		{
			this.connectedPaths.Clear();
			foreach (PathSpline pathSpline in UnityEngine.Object.FindObjectsOfType<PathSpline>())
			{
				if (!string.IsNullOrEmpty(pathSpline.id))
				{
					string[] array2 = pathSpline.id.Split('_', StringSplitOptions.None);
					if ((array2[1] == this.id || array2[2] == this.id) && !this.connectedPaths.Contains(pathSpline))
					{
						this.connectedPaths.Add(pathSpline);
					}
				}
			}
		}

		// Token: 0x0600D51B RID: 54555 RVA: 0x00574034 File Offset: 0x00572234
		public void DisconnectPathSplines()
		{
			for (int i = 0; i < this.connectedPaths.Count; i++)
			{
				this.connectedPaths[i].Disconnect();
			}
		}

		// Token: 0x0400A45F RID: 42079
		public List<PathSpline> connectedPaths = new List<PathSpline>();

		// Token: 0x0400A460 RID: 42080
		public PathReverseData frontReverseData;

		// Token: 0x0400A461 RID: 42081
		public PathReverseData backReverseData;

		// Token: 0x0400A462 RID: 42082
		public bool useReverse;

		// Token: 0x0400A463 RID: 42083
		public PathDestination.GDelegate79 SelectedPathDestinationEvent;

		// Token: 0x0400A464 RID: 42084
		public PathDestination.GDelegate80 DeselectedPathDestinationEvent;

		// Token: 0x02003263 RID: 12899
		// (Invoke) Token: 0x06014447 RID: 83015
		public delegate void GDelegate79(PathDestination part);

		// Token: 0x02003264 RID: 12900
		// (Invoke) Token: 0x0601444B RID: 83019
		public delegate void GDelegate80(PathDestination part);
	}
}
