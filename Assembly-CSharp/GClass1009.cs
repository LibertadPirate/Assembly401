using System;
using System.Collections;

// Token: 0x02000979 RID: 2425
public class GClass1009
{
	// Token: 0x17000B92 RID: 2962
	// (get) Token: 0x06004F1E RID: 20254 RVA: 0x001ACCB8 File Offset: 0x001AAEB8
	public int RowCount
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000B93 RID: 2963
	// (get) Token: 0x06004F1F RID: 20255 RVA: 0x001ACCC0 File Offset: 0x001AAEC0
	public int ColumnCount
	{
		get
		{
			return this.Int_1;
		}
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x001ACCC8 File Offset: 0x001AAEC8
	public GClass1009()
	{
		this.ArrayList_0 = new ArrayList();
		this.Int_0 = 0;
		this.Int_1 = 0;
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x003C1270 File Offset: 0x003BF470
	public GClass1009(int m, int n)
	{
		this.Int_0 = m;
		this.Int_1 = n;
		this.ArrayList_0 = new ArrayList(m);
		for (int i = 0; i < m; i++)
		{
			this.ArrayList_0.Add(new ArrayList(n));
			for (int j = 0; j < n; j++)
			{
				((ArrayList)this.ArrayList_0[i]).Add(MathHelperClass.Zero);
			}
		}
	}

	// Token: 0x06004F22 RID: 20258 RVA: 0x003C12E4 File Offset: 0x003BF4E4
	public GClass1009(int n)
	{
		this.Int_0 = n;
		this.Int_1 = n;
		this.ArrayList_0 = new ArrayList(n);
		for (int i = 0; i < n; i++)
		{
			this.ArrayList_0.Add(new ArrayList(n));
			for (int j = 0; j < n; j++)
			{
				((ArrayList)this.ArrayList_0[i]).Add(MathHelperClass.Zero);
			}
		}
	}

	// Token: 0x06004F23 RID: 20259 RVA: 0x003C1358 File Offset: 0x003BF558
	public GClass1009(MathHelperClass x)
	{
		this.Int_0 = 1;
		this.Int_1 = 1;
		this.ArrayList_0 = new ArrayList(1);
		this.ArrayList_0.Add(new ArrayList(1));
		((ArrayList)this.ArrayList_0[0]).Add(x);
	}

	// Token: 0x06004F24 RID: 20260 RVA: 0x003C13B0 File Offset: 0x003BF5B0
	public GClass1009(MathHelperClass[,] values)
	{
		if (values == null)
		{
			this.ArrayList_0 = new ArrayList();
			this.Int_1 = 0;
			this.Int_0 = 0;
		}
		this.Int_0 = (int)values.GetLongLength(0);
		this.Int_1 = (int)values.GetLongLength(1);
		this.ArrayList_0 = new ArrayList(this.Int_0);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.ArrayList_0.Add(new ArrayList(this.Int_1));
			for (int j = 0; j < this.Int_1; j++)
			{
				((ArrayList)this.ArrayList_0[i]).Add(values[i, j]);
			}
		}
	}

	// Token: 0x06004F25 RID: 20261 RVA: 0x003C1464 File Offset: 0x003BF664
	public GClass1009(MathHelperClass[] values)
	{
		if (values == null)
		{
			this.ArrayList_0 = new ArrayList();
			this.Int_1 = 0;
			this.Int_0 = 0;
		}
		this.Int_0 = values.Length;
		this.Int_1 = 1;
		this.ArrayList_0 = new ArrayList(this.Int_0);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.ArrayList_0.Add(new ArrayList(1));
			((ArrayList)this.ArrayList_0[i]).Add(values[i]);
		}
	}

	// Token: 0x06004F26 RID: 20262 RVA: 0x003C14F4 File Offset: 0x003BF6F4
	public GClass1009(double x)
	{
		this.Int_0 = 1;
		this.Int_1 = 1;
		this.ArrayList_0 = new ArrayList(1);
		this.ArrayList_0.Add(new ArrayList(1));
		((ArrayList)this.ArrayList_0[0]).Add(new MathHelperClass(x));
	}

	// Token: 0x06004F27 RID: 20263 RVA: 0x003C1550 File Offset: 0x003BF750
	public GClass1009(double[,] values)
	{
		if (values == null)
		{
			this.ArrayList_0 = new ArrayList();
			this.Int_1 = 0;
			this.Int_0 = 0;
		}
		this.Int_0 = (int)values.GetLongLength(0);
		this.Int_1 = (int)values.GetLongLength(1);
		this.ArrayList_0 = new ArrayList(this.Int_0);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.ArrayList_0.Add(new ArrayList(this.Int_1));
			for (int j = 0; j < this.Int_1; j++)
			{
				((ArrayList)this.ArrayList_0[i]).Add(new MathHelperClass(values[i, j]));
			}
		}
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x003C160C File Offset: 0x003BF80C
	public GClass1009(double[] values)
	{
		if (values == null)
		{
			this.ArrayList_0 = new ArrayList();
			this.Int_1 = 0;
			this.Int_0 = 0;
		}
		this.Int_0 = values.Length;
		this.Int_1 = 1;
		this.ArrayList_0 = new ArrayList(this.Int_0);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.ArrayList_0.Add(new ArrayList(1));
			((ArrayList)this.ArrayList_0[i]).Add(new MathHelperClass(values[i]));
		}
	}

	// Token: 0x06004F29 RID: 20265 RVA: 0x003C16A0 File Offset: 0x003BF8A0
	public GClass1009(string matrix_string)
	{
		matrix_string = matrix_string.Replace(" ", "");
		string[] array = matrix_string.Split(new char[]
		{
			';'
		});
		this.Int_0 = array.Length;
		this.ArrayList_0 = new ArrayList(this.Int_0);
		this.Int_1 = 0;
		for (int i = 0; i < this.Int_0; i++)
		{
			this.ArrayList_0.Add(new ArrayList());
		}
		for (int j = 1; j <= this.Int_0; j++)
		{
			string[] array2 = array[j - 1].Split(new char[]
			{
				','
			});
			for (int k = 1; k <= array2.Length; k++)
			{
				this[j, k] = new MathHelperClass(Convert.ToDouble(array2[k - 1]));
			}
		}
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x001ACCE9 File Offset: 0x001AAEE9
	public static GClass1009 E(int n, int j)
	{
		GClass1009 gclass = GClass1009.Zeros(n, 1);
		gclass[j] = MathHelperClass.One;
		return gclass;
	}

	// Token: 0x06004F2B RID: 20267 RVA: 0x001ACCFE File Offset: 0x001AAEFE
	public static MathHelperClass KroneckerDelta(int i, int j)
	{
		return new MathHelperClass((double)Math.Min(Math.Abs(i - j), 1));
	}

	// Token: 0x06004F2C RID: 20268 RVA: 0x003C1770 File Offset: 0x003BF970
	public static GClass1009 ChessboardMatrix(int m, int n, bool even)
	{
		GClass1009 gclass = new GClass1009(m, n);
		if (even)
		{
			for (int i = 1; i <= m; i++)
			{
				for (int j = 1; j <= n; j++)
				{
					gclass[i, j] = GClass1009.KroneckerDelta((i + j) % 2, 0);
				}
			}
		}
		else
		{
			for (int k = 1; k <= m; k++)
			{
				for (int l = 1; l <= n; l++)
				{
					gclass[k, l] = GClass1009.KroneckerDelta((k + l) % 2, 1);
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F2D RID: 20269 RVA: 0x003C17E8 File Offset: 0x003BF9E8
	public static GClass1009 ChessboardMatrix(int n, bool even)
	{
		GClass1009 gclass = new GClass1009(n);
		if (even)
		{
			for (int i = 1; i <= n; i++)
			{
				for (int j = 1; j <= n; j++)
				{
					gclass[i, j] = GClass1009.KroneckerDelta((i + j) % 2, 0);
				}
			}
		}
		else
		{
			for (int k = 1; k <= n; k++)
			{
				for (int l = 1; l <= n; l++)
				{
					gclass[k, l] = GClass1009.KroneckerDelta((k + l) % 2, 1);
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F2E RID: 20270 RVA: 0x001ACD14 File Offset: 0x001AAF14
	public static GClass1009 Zeros(int m, int n)
	{
		return new GClass1009(m, n);
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x001ACD1D File Offset: 0x001AAF1D
	public static GClass1009 Zeros(int n)
	{
		return new GClass1009(n);
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x003C1860 File Offset: 0x003BFA60
	public static GClass1009 Ones(int m, int n)
	{
		GClass1009 gclass = new GClass1009(m, n);
		for (int i = 0; i < m; i++)
		{
			for (int j = 0; j < n; j++)
			{
				((ArrayList)gclass.ArrayList_0[i])[j] = MathHelperClass.One;
			}
		}
		return gclass;
	}

	// Token: 0x06004F31 RID: 20273 RVA: 0x003C18AC File Offset: 0x003BFAAC
	public static GClass1009 Ones(int n)
	{
		GClass1009 gclass = new GClass1009(n);
		for (int i = 0; i < n; i++)
		{
			for (int j = 0; j < n; j++)
			{
				((ArrayList)gclass.ArrayList_0[i])[j] = MathHelperClass.One;
			}
		}
		return gclass;
	}

	// Token: 0x06004F32 RID: 20274 RVA: 0x001ACD25 File Offset: 0x001AAF25
	public static GClass1009 Identity(int n)
	{
		return GClass1009.Diag(GClass1009.Ones(n, 1));
	}

	// Token: 0x06004F33 RID: 20275 RVA: 0x001ACD33 File Offset: 0x001AAF33
	public static GClass1009 Eye(int n)
	{
		return GClass1009.Identity(n);
	}

	// Token: 0x06004F34 RID: 20276 RVA: 0x003C18F8 File Offset: 0x003BFAF8
	public static GClass1009 VerticalConcat(GClass1009 A, GClass1009 B)
	{
		GClass1009 gclass = A.Column(1);
		for (int i = 2; i <= A.ColumnCount; i++)
		{
			gclass.InsertColumn(A.Column(i), i);
		}
		for (int j = 1; j <= B.ColumnCount; j++)
		{
			gclass.InsertColumn(B.Column(j), gclass.ColumnCount + 1);
		}
		return gclass;
	}

	// Token: 0x06004F35 RID: 20277 RVA: 0x003C1954 File Offset: 0x003BFB54
	public static GClass1009 VerticalConcat(GClass1009[] A)
	{
		if (A == null)
		{
			throw new ArgumentNullException();
		}
		if (A.Length == 1)
		{
			return A[0];
		}
		GClass1009 gclass = GClass1009.VerticalConcat(A[0], A[1]);
		for (int i = 2; i < A.Length; i++)
		{
			gclass = GClass1009.VerticalConcat(gclass, A[i]);
		}
		return gclass;
	}

	// Token: 0x06004F36 RID: 20278 RVA: 0x003C199C File Offset: 0x003BFB9C
	public static GClass1009 HorizontalConcat(GClass1009 A, GClass1009 B)
	{
		GClass1009 gclass = A.Row(1);
		for (int i = 2; i <= A.RowCount; i++)
		{
			gclass.InsertRow(A.Row(i), i);
		}
		for (int j = 1; j <= B.RowCount; j++)
		{
			gclass.InsertRow(B.Row(j), gclass.RowCount + 1);
		}
		return gclass;
	}

	// Token: 0x06004F37 RID: 20279 RVA: 0x003C19F8 File Offset: 0x003BFBF8
	public static GClass1009 HorizontalConcat(GClass1009[] A)
	{
		if (A == null)
		{
			throw new ArgumentNullException();
		}
		if (A.Length == 1)
		{
			return A[0];
		}
		GClass1009 gclass = GClass1009.HorizontalConcat(A[0], A[1]);
		for (int i = 2; i < A.Length; i++)
		{
			gclass = GClass1009.HorizontalConcat(gclass, A[i]);
		}
		return gclass;
	}

	// Token: 0x06004F38 RID: 20280 RVA: 0x003C1A40 File Offset: 0x003BFC40
	public static GClass1009 Diag(GClass1009 diag_vector)
	{
		int num = diag_vector.VectorLength();
		if (num == 0)
		{
			throw new ArgumentException("diag_vector must be 1xN or Nx1");
		}
		GClass1009 gclass = new GClass1009(num, num);
		for (int i = 1; i <= num; i++)
		{
			gclass[i, i] = diag_vector[i];
		}
		return gclass;
	}

	// Token: 0x06004F39 RID: 20281 RVA: 0x003C1A88 File Offset: 0x003BFC88
	public static GClass1009 Diag(GClass1009 diag_vector, int offset)
	{
		int num = diag_vector.VectorLength();
		if (num == 0)
		{
			throw new ArgumentException("diag_vector must be 1xN or Nx1.");
		}
		GClass1009 gclass = new GClass1009(num + Math.Abs(offset), num + Math.Abs(offset));
		num = gclass.RowCount;
		if (offset >= 0)
		{
			for (int i = 1; i <= num - offset; i++)
			{
				gclass[i, i + offset] = diag_vector[i];
			}
		}
		else
		{
			for (int j = 1; j <= num + offset; j++)
			{
				gclass[j - offset, j] = diag_vector[j];
			}
		}
		return gclass;
	}

	// Token: 0x06004F3A RID: 20282 RVA: 0x003C1B0C File Offset: 0x003BFD0C
	public static GClass1009 TriDiag(MathHelperClass l, MathHelperClass d, MathHelperClass u, int n)
	{
		if (n <= 1)
		{
			throw new ArgumentException("Matrix dimension must greater than one.");
		}
		return GClass1009.Diag(l * GClass1009.Ones(n - 1, 1), -1) + GClass1009.Diag(d * GClass1009.Ones(n, 1)) + GClass1009.Diag(u * GClass1009.Ones(n - 1, 1), 1);
	}

	// Token: 0x06004F3B RID: 20283 RVA: 0x003C1B70 File Offset: 0x003BFD70
	public static GClass1009 TriDiag(GClass1009 l, GClass1009 d, GClass1009 u)
	{
		int num = l.VectorLength();
		int num2 = d.VectorLength();
		int num3 = u.VectorLength();
		if (num * num2 * num3 == 0)
		{
			throw new ArgumentException("At least one of the paramter matrices is not a vector.");
		}
		if (num != num3)
		{
			throw new ArgumentException("Lower and upper secondary diagonal must have the same length.");
		}
		if (num + 1 != num2)
		{
			throw new ArgumentException("Main diagonal must have exactly one element more than the secondary diagonals.");
		}
		return GClass1009.Diag(l, -1) + GClass1009.Diag(d) + GClass1009.Diag(u, 1);
	}

	// Token: 0x06004F3C RID: 20284 RVA: 0x003C1BE0 File Offset: 0x003BFDE0
	public static MathHelperClass Dot(GClass1009 v, GClass1009 w)
	{
		int num = v.VectorLength();
		int num2 = w.VectorLength();
		if (num == 0 || num2 == 0)
		{
			throw new ArgumentException("Arguments need to be vectors.");
		}
		if (num != num2)
		{
			throw new ArgumentException("Vectors must be of the same length.");
		}
		MathHelperClass mathHelperClass = MathHelperClass.Zero;
		for (int i = 1; i <= num; i++)
		{
			mathHelperClass += v[i] * w[i];
		}
		return mathHelperClass;
	}

	// Token: 0x06004F3D RID: 20285 RVA: 0x001ACD3B File Offset: 0x001AAF3B
	public static MathHelperClass Fib(int n)
	{
		GClass1009 gclass = GClass1009.Ones(2, 2);
		gclass[2, 2] = MathHelperClass.Zero;
		return (gclass ^ n - 1)[1, 1];
	}

	// Token: 0x06004F3E RID: 20286 RVA: 0x001ACD60 File Offset: 0x001AAF60
	public static GClass1009 RandomGraph(int n)
	{
		GClass1009 gclass = GClass1009.Random(n, n);
		return gclass - GClass1009.Diag(gclass.DiagVector());
	}

	// Token: 0x06004F3F RID: 20287 RVA: 0x003C1C4C File Offset: 0x003BFE4C
	public static GClass1009 RandomGraph(int n, double p)
	{
		GClass1009 gclass = new GClass1009(n);
		Random random = new Random();
		for (int i = 1; i <= n; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				if (i == j)
				{
					gclass[i, j] = MathHelperClass.Zero;
				}
				else if (random.NextDouble() < p)
				{
					gclass[i, j] = new MathHelperClass(random.NextDouble());
				}
				else
				{
					gclass[i, j] = new MathHelperClass(double.PositiveInfinity);
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F40 RID: 20288 RVA: 0x003C1CC8 File Offset: 0x003BFEC8
	public static GClass1009 Random(int m, int n)
	{
		GClass1009 gclass = new GClass1009(m, n);
		Random random = new Random();
		for (int i = 1; i <= m; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				gclass[i, j] = new MathHelperClass(random.NextDouble());
			}
		}
		return gclass;
	}

	// Token: 0x06004F41 RID: 20289 RVA: 0x003C1D10 File Offset: 0x003BFF10
	public static GClass1009 Random(int n)
	{
		GClass1009 gclass = new GClass1009(n);
		Random random = new Random();
		for (int i = 1; i <= n; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				gclass[i, j] = new MathHelperClass(random.NextDouble());
			}
		}
		return gclass;
	}

	// Token: 0x06004F42 RID: 20290 RVA: 0x003C1D58 File Offset: 0x003BFF58
	public static GClass1009 Random(int n, int lo, int hi)
	{
		GClass1009 gclass = new GClass1009(n);
		Random random = new Random();
		for (int i = 1; i <= n; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				gclass[i, j] = new MathHelperClass((double)random.Next(lo, hi));
			}
		}
		return gclass;
	}

	// Token: 0x06004F43 RID: 20291 RVA: 0x003C1DA4 File Offset: 0x003BFFA4
	public static GClass1009 RandomZeroOne(int m, int n, double p)
	{
		GClass1009 gclass = new GClass1009(m, n);
		Random random = new Random();
		for (int i = 1; i <= m; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				if (random.NextDouble() <= p)
				{
					gclass[i, j] = MathHelperClass.One;
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F44 RID: 20292 RVA: 0x003C1DF0 File Offset: 0x003BFFF0
	public static GClass1009 RandomZeroOne(int n, double p)
	{
		GClass1009 gclass = new GClass1009(n, n);
		Random random = new Random();
		for (int i = 1; i <= n; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				if (random.NextDouble() <= p)
				{
					gclass[i, j] = MathHelperClass.One;
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F45 RID: 20293 RVA: 0x003C1E3C File Offset: 0x003C003C
	public static GClass1009 Random(int m, int n, int lo, int hi)
	{
		GClass1009 gclass = new GClass1009(m, n);
		Random random = new Random();
		for (int i = 1; i <= m; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				gclass[i, j] = new MathHelperClass((double)random.Next(lo, hi));
			}
		}
		return gclass;
	}

	// Token: 0x06004F46 RID: 20294 RVA: 0x003C1E88 File Offset: 0x003C0088
	public static GClass1009 Vandermonde(MathHelperClass[] x)
	{
		if (x != null && x.Length >= 1)
		{
			int num = x.Length - 1;
			GClass1009 gclass = new GClass1009(num + 1);
			for (int i = 0; i <= num; i++)
			{
				for (int j = 0; j <= num; j++)
				{
					gclass[i + 1, j + 1] = MathHelperClass.Pow(x[i], (double)j);
				}
			}
			return gclass;
		}
		throw new ArgumentNullException();
	}

	// Token: 0x06004F47 RID: 20295 RVA: 0x003C1EE4 File Offset: 0x003C00E4
	public static GClass1009[] Floyd(GClass1009 adjacence_matrix)
	{
		if (!adjacence_matrix.IsSquare())
		{
			throw new ArgumentException("Expected square matrix.");
		}
		if (!adjacence_matrix.IsReal())
		{
			throw new ArgumentException("Adjacence matrices are expected to be real.");
		}
		int rowCount = adjacence_matrix.RowCount;
		GClass1009 gclass = adjacence_matrix.Clone();
		GClass1009 gclass2 = new GClass1009(rowCount);
		for (int i = 1; i <= rowCount; i++)
		{
			for (int j = 1; j <= rowCount; j++)
			{
				for (int k = 1; k <= rowCount; k++)
				{
					double num = gclass[j, i].Re + gclass[i, k].Re;
					if (num < gclass[j, k].Re)
					{
						gclass[j, k].Re = num;
						gclass2[j, k].Re = (double)i;
					}
				}
			}
		}
		return new GClass1009[]
		{
			gclass,
			gclass2
		};
	}

	// Token: 0x06004F48 RID: 20296 RVA: 0x003C1FC0 File Offset: 0x003C01C0
	public static ArrayList FloydPath(GClass1009 P, int i, int j)
	{
		if (!P.IsSquare())
		{
			throw new ArgumentException("Path matrix must be square.");
		}
		if (!P.IsReal())
		{
			throw new ArgumentException("Adjacence matrices are expected to be real.");
		}
		ArrayList arrayList = new ArrayList();
		arrayList.Add(i);
		while (P[i, j] != 0.0)
		{
			i = Convert.ToInt32(P[i, j]);
			arrayList.Add(i);
		}
		arrayList.Add(j);
		return arrayList;
	}

	// Token: 0x06004F49 RID: 20297 RVA: 0x003C204C File Offset: 0x003C024C
	public static GClass1009 DFS(GClass1009 adjacence_matrix, int root)
	{
		if (!adjacence_matrix.IsSquare())
		{
			throw new ArgumentException("Adjacence matrices are expected to be square.");
		}
		if (!adjacence_matrix.IsReal())
		{
			throw new ArgumentException("Adjacence matrices are expected to be real.");
		}
		int rowCount = adjacence_matrix.RowCount;
		if (root >= 1 && root <= rowCount)
		{
			GClass1009 gclass = new GClass1009(rowCount);
			bool[] array = new bool[rowCount + 1];
			Stack stack = new Stack();
			stack.Push(root);
			array[root] = true;
			ArrayList[] array2 = new ArrayList[rowCount + 1];
			for (int i = 1; i <= rowCount; i++)
			{
				array2[i] = new ArrayList();
				for (int j = 1; j <= rowCount; j++)
				{
					if (adjacence_matrix[i, j].Re != 0.0 && adjacence_matrix[i, j].Im != double.PositiveInfinity)
					{
						array2[i].Add(j);
					}
				}
			}
			while (stack.Count > 0)
			{
				int num = (int)stack.Peek();
				if (array2[num].Count > 0)
				{
					int num2 = (int)array2[num][0];
					if (!array[num2])
					{
						array[num2] = true;
						gclass[num, num2].Re = 1.0;
						stack.Push(num2);
					}
					array2[num].RemoveAt(0);
				}
				else
				{
					stack.Pop();
				}
			}
			return gclass;
		}
		throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");
	}

	// Token: 0x06004F4A RID: 20298 RVA: 0x003C21C0 File Offset: 0x003C03C0
	public static GClass1009 BFS(GClass1009 adjacence_matrix, int root)
	{
		if (!adjacence_matrix.IsSquare())
		{
			throw new ArgumentException("Adjacence matrices are expected to be square.");
		}
		if (!adjacence_matrix.IsReal())
		{
			throw new ArgumentException("Adjacence matrices are expected to be real.");
		}
		int rowCount = adjacence_matrix.RowCount;
		if (root >= 1 && root <= rowCount)
		{
			GClass1009 gclass = new GClass1009(rowCount);
			bool[] array = new bool[rowCount + 1];
			Queue queue = new Queue();
			queue.Enqueue(root);
			array[root] = true;
			ArrayList[] array2 = new ArrayList[rowCount + 1];
			for (int i = 1; i <= rowCount; i++)
			{
				array2[i] = new ArrayList();
				for (int j = 1; j <= rowCount; j++)
				{
					if (adjacence_matrix[i, j].Re != 0.0 && adjacence_matrix[i, j].Re != double.PositiveInfinity)
					{
						array2[i].Add(j);
					}
				}
			}
			while (queue.Count > 0)
			{
				int num = (int)queue.Peek();
				if (array2[num].Count > 0)
				{
					int num2 = (int)array2[num][0];
					if (!array[num2])
					{
						array[num2] = true;
						gclass[num, num2].Re = 1.0;
						queue.Enqueue(num2);
					}
					array2[num].RemoveAt(0);
				}
				else
				{
					queue.Dequeue();
				}
			}
			return gclass;
		}
		throw new ArgumentException("Root must be a vertex of the graph, e.i. in {1, ..., n}.");
	}

	// Token: 0x06004F4B RID: 20299 RVA: 0x003C2334 File Offset: 0x003C0534
	public static GClass1009 ZeroOneRandom(int m, int n, double p)
	{
		Random random = new Random();
		GClass1009 gclass = GClass1009.Zeros(m, n);
		for (int i = 1; i <= m; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				if (random.NextDouble() <= p)
				{
					gclass[i, j] = MathHelperClass.One;
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F4C RID: 20300 RVA: 0x003C2380 File Offset: 0x003C0580
	public static GClass1009 ZeroOneRandom(int n, double p)
	{
		Random random = new Random();
		GClass1009 gclass = GClass1009.Zeros(n);
		for (int i = 1; i <= n; i++)
		{
			for (int j = 1; j <= n; j++)
			{
				if (random.NextDouble() <= p)
				{
					gclass[i, j] = MathHelperClass.One;
				}
			}
		}
		return gclass;
	}

	// Token: 0x06004F4D RID: 20301 RVA: 0x003C23CC File Offset: 0x003C05CC
	public static GClass1009[] smethod_0(GClass1009 x)
	{
		int num = x.VectorLength();
		if (num == 0)
		{
			throw new InvalidOperationException("Expected vector as argument.");
		}
		GClass1009 gclass = x / x.Norm();
		GClass1009 gclass2 = gclass.Extract(2, num, 1, 1);
		MathHelperClass mathHelperClass = GClass1009.Dot(gclass2, gclass2);
		GClass1009 gclass3 = GClass1009.Zeros(num, 1);
		gclass3[1] = MathHelperClass.One;
		gclass3.Insert(2, 1, gclass2);
		double x2 = 0.0;
		if (mathHelperClass != 0.0)
		{
			MathHelperClass b = MathHelperClass.Sqrt(gclass[1] * gclass[1] + mathHelperClass);
			if (gclass[1].Re <= 0.0)
			{
				gclass3[1] = gclass[1] - b;
			}
			else
			{
				gclass3[1] = -mathHelperClass / (gclass[1] + b);
			}
			x2 = 2.0 * gclass3[1].Re * gclass3[1].Re / (mathHelperClass.Re + gclass3[1].Re * gclass3[1].Re);
			gclass3 /= gclass3[1];
		}
		return new GClass1009[]
		{
			gclass3,
			new GClass1009(x2)
		};
	}

	// Token: 0x06004F4E RID: 20302 RVA: 0x003C2530 File Offset: 0x003C0730
	public static GClass1009 BlockMatrix(GClass1009 A, GClass1009 B, GClass1009 C, GClass1009 D)
	{
		if (A.RowCount == B.RowCount && C.RowCount == D.RowCount && A.ColumnCount == C.ColumnCount)
		{
			if (B.ColumnCount == D.ColumnCount)
			{
				GClass1009 gclass = new GClass1009(A.RowCount + C.RowCount, A.ColumnCount + B.ColumnCount);
				for (int i = 1; i <= gclass.Int_0; i++)
				{
					for (int j = 1; j <= gclass.Int_1; j++)
					{
						if (i <= A.RowCount)
						{
							if (j <= A.ColumnCount)
							{
								gclass[i, j] = A[i, j];
							}
							else
							{
								gclass[i, j] = B[i, j - A.ColumnCount];
							}
						}
						else if (j <= C.ColumnCount)
						{
							gclass[i, j] = C[i - A.RowCount, j];
						}
						else
						{
							gclass[i, j] = D[i - A.RowCount, j - C.ColumnCount];
						}
					}
				}
				return gclass;
			}
		}
		throw new ArgumentException("Matrix dimensions must agree.");
	}

	// Token: 0x06004F4F RID: 20303 RVA: 0x003C265C File Offset: 0x003C085C
	public static GClass1009 Solve(GClass1009 A, GClass1009 b)
	{
		GClass1009 gclass = A.Clone();
		GClass1009 gclass2 = b.Clone();
		if (!gclass.IsSquare())
		{
			throw new InvalidOperationException("Cannot uniquely solve non-square equation system.");
		}
		int rowCount = gclass.RowCount;
		gclass2 = gclass.LUSafe() * gclass2;
		(gclass.ExtractLowerTrapeze() - GClass1009.Diag(gclass.DiagVector()) + GClass1009.Identity(rowCount)).ForwardInsertion(gclass2);
		gclass.ExtractUpperTrapeze().BackwardInsertion(gclass2);
		return gclass2;
	}

	// Token: 0x06004F50 RID: 20304 RVA: 0x003C26D4 File Offset: 0x003C08D4
	public GClass1009 Re()
	{
		GClass1009 gclass = new GClass1009(this.Int_0, this.Int_1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				gclass[i, j] = new MathHelperClass(this[i, j].Re);
			}
		}
		return gclass;
	}

	// Token: 0x06004F51 RID: 20305 RVA: 0x003C2730 File Offset: 0x003C0930
	public GClass1009 Im()
	{
		GClass1009 gclass = new GClass1009(this.Int_0, this.Int_1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				gclass[i, j] = new MathHelperClass(this[i, j].Im);
			}
		}
		return gclass;
	}

	// Token: 0x06004F52 RID: 20306 RVA: 0x003C278C File Offset: 0x003C098C
	public GClass1009[] HessenbergHouseholder()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot perform Hessenberg Householder decomposition of non-square matrix.");
		}
		int int_ = this.Int_0;
		GClass1009 gclass = GClass1009.Identity(int_);
		GClass1009 gclass2 = this.Clone();
		GClass1009[] array = new GClass1009[2];
		for (int i = 1; i <= int_ - 2; i++)
		{
			array = GClass1009.smethod_0(gclass2.Extract(i + 1, int_, i, i));
			GClass1009 a = GClass1009.Identity(i);
			GClass1009 gclass3 = GClass1009.Zeros(i, int_ - i);
			GClass1009 gclass4 = GClass1009.Identity(array[0].VectorLength()) - array[1][1, 1] * array[0] * array[0].Transpose();
			gclass2.Insert(i + 1, i, gclass4 * gclass2.Extract(i + 1, int_, i, int_));
			gclass2.Insert(1, i + 1, gclass2.Extract(1, int_, i + 1, int_) * gclass4);
			GClass1009 b = GClass1009.BlockMatrix(a, gclass3, gclass3.Transpose(), gclass4);
			gclass *= b;
		}
		return new GClass1009[]
		{
			gclass2,
			gclass
		};
	}

	// Token: 0x06004F53 RID: 20307 RVA: 0x003C28A8 File Offset: 0x003C0AA8
	public GClass1009 Extract(int i1, int i2, int j1, int j2)
	{
		if (i2 >= i1 && j2 >= j1 && i1 > 0 && j2 > 0 && i2 <= this.Int_0 && j2 <= this.Int_1)
		{
			GClass1009 gclass = new GClass1009(i2 - i1 + 1, j2 - j1 + 1);
			for (int k = i1; k <= i2; k++)
			{
				for (int l = j1; l <= j2; l++)
				{
					gclass[k - i1 + 1, l - j1 + 1] = this[k, l];
				}
			}
			return gclass;
		}
		throw new ArgumentException("Index exceeds matrix dimension.");
	}

	// Token: 0x06004F54 RID: 20308 RVA: 0x003C292C File Offset: 0x003C0B2C
	public GClass1009 ExtractLowerTrapeze()
	{
		GClass1009 gclass = new GClass1009(this.Int_0, this.Int_1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= i; j++)
			{
				gclass[i, j] = this[i, j];
			}
		}
		return gclass;
	}

	// Token: 0x06004F55 RID: 20309 RVA: 0x003C297C File Offset: 0x003C0B7C
	public GClass1009 ExtractUpperTrapeze()
	{
		GClass1009 gclass = new GClass1009(this.Int_0, this.Int_1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = i; j <= this.Int_1; j++)
			{
				gclass[i, j] = this[i, j];
			}
		}
		return gclass;
	}

	// Token: 0x06004F56 RID: 20310 RVA: 0x003C29D0 File Offset: 0x003C0BD0
	public GClass1009[] ColumnVectorize()
	{
		GClass1009[] array = new GClass1009[this.Int_1];
		for (int i = 1; i <= array.Length; i++)
		{
			array[i] = this.Column(i);
		}
		return array;
	}

	// Token: 0x06004F57 RID: 20311 RVA: 0x003C2A04 File Offset: 0x003C0C04
	public GClass1009[] RowVectorize()
	{
		GClass1009[] array = new GClass1009[this.Int_0];
		for (int i = 1; i <= array.Length; i++)
		{
			array[i] = this.Row(i);
		}
		return array;
	}

	// Token: 0x06004F58 RID: 20312 RVA: 0x001ACD79 File Offset: 0x001AAF79
	public void VerticalFlip()
	{
		this.ArrayList_0.Reverse();
	}

	// Token: 0x06004F59 RID: 20313 RVA: 0x003C2A38 File Offset: 0x003C0C38
	public void HorizontalFlip()
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			((ArrayList)this.ArrayList_0[i]).Reverse();
		}
	}

	// Token: 0x06004F5A RID: 20314 RVA: 0x003C2A6C File Offset: 0x003C0C6C
	public void SwapColumns(int j1, int j2)
	{
		if (j1 <= 0 || j1 > this.Int_1 || j2 <= 0 || j2 > this.Int_1)
		{
			throw new ArgumentException("Indices must be positive and <= number of cols.");
		}
		if (j1 == j2)
		{
			return;
		}
		j1--;
		j2--;
		for (int i = 0; i < this.Int_0; i++)
		{
			object value = ((ArrayList)this.ArrayList_0[i])[j1];
			((ArrayList)this.ArrayList_0[i])[j1] = ((ArrayList)this.ArrayList_0[i])[j2];
			((ArrayList)this.ArrayList_0[i])[j2] = value;
		}
	}

	// Token: 0x06004F5B RID: 20315 RVA: 0x003C2B30 File Offset: 0x003C0D30
	public void SwapRows(int i1, int i2)
	{
		if (i1 <= 0 || i1 > this.Int_0 || i2 <= 0 || i2 > this.Int_0)
		{
			throw new ArgumentException("Indices must be positive and <= number of rows.");
		}
		if (i1 == i2)
		{
			return;
		}
		ArrayList value = (ArrayList)this.ArrayList_0[--i1];
		this.ArrayList_0[i1] = this.ArrayList_0[--i2];
		this.ArrayList_0[i2] = value;
	}

	// Token: 0x06004F5C RID: 20316 RVA: 0x001ACD86 File Offset: 0x001AAF86
	public void DeleteRow(int i)
	{
		if (i <= 0 || i > this.Int_0)
		{
			throw new ArgumentException("Index must be positive and <= number of rows.");
		}
		this.ArrayList_0.RemoveAt(i - 1);
		this.Int_0--;
	}

	// Token: 0x06004F5D RID: 20317 RVA: 0x003C2BAC File Offset: 0x003C0DAC
	public void DeleteColumn(int j)
	{
		if (j > 0 && j <= this.Int_1)
		{
			for (int i = 0; i < this.Int_0; i++)
			{
				((ArrayList)this.ArrayList_0[i]).RemoveAt(j - 1);
			}
			this.Int_1--;
			return;
		}
		throw new ArgumentException("Index must be positive and <= number of cols.");
	}

	// Token: 0x06004F5E RID: 20318 RVA: 0x001ACDBC File Offset: 0x001AAFBC
	public GClass1009 ExtractRow(int i)
	{
		GClass1009 result = this.Row(i);
		this.DeleteRow(i);
		return result;
	}

	// Token: 0x06004F5F RID: 20319 RVA: 0x001ACDCC File Offset: 0x001AAFCC
	public GClass1009 ExtractColumn(int j)
	{
		if (j <= 0 || j > this.Int_1)
		{
			throw new ArgumentException("Index must be positive and <= number of cols.");
		}
		GClass1009 result = this.Column(j);
		this.DeleteColumn(j);
		return result;
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x003C2C0C File Offset: 0x003C0E0C
	public void InsertRow(GClass1009 row, int i)
	{
		int num = row.VectorLength();
		if (num == 0)
		{
			throw new InvalidOperationException("Row must be a vector of length > 0.");
		}
		if (i <= 0)
		{
			throw new ArgumentException("Row index must be positive.");
		}
		if (i > this.Int_0)
		{
			this[i, num] = MathHelperClass.Zero;
		}
		else if (num > this.Int_1)
		{
			this[i, num] = MathHelperClass.Zero;
			this.Int_0++;
		}
		else
		{
			this.Int_0++;
		}
		this.ArrayList_0.Insert(--i, new ArrayList(num));
		for (int j = 1; j <= num; j++)
		{
			((ArrayList)this.ArrayList_0[i]).Add(row[j]);
		}
		for (int k = num; k < this.Int_1; k++)
		{
			((ArrayList)this.ArrayList_0[i]).Add(MathHelperClass.Zero);
		}
	}

	// Token: 0x06004F61 RID: 20321 RVA: 0x003C2CFC File Offset: 0x003C0EFC
	public void Insert(int i, int j, GClass1009 M)
	{
		for (int k = 1; k <= M.Int_0; k++)
		{
			for (int l = 1; l <= M.Int_1; l++)
			{
				this[i + k - 1, j + l - 1] = M[k, l];
			}
		}
	}

	// Token: 0x06004F62 RID: 20322 RVA: 0x003C2D44 File Offset: 0x003C0F44
	public void InsertColumn(GClass1009 col, int j)
	{
		int num = col.VectorLength();
		if (num == 0)
		{
			throw new InvalidOperationException("Row must be a vector of length > 0.");
		}
		if (j <= 0)
		{
			throw new ArgumentException("Row index must be positive.");
		}
		if (j > this.Int_1)
		{
			this[num, j] = MathHelperClass.Zero;
		}
		else
		{
			this.Int_1++;
		}
		if (num > this.Int_0)
		{
			this[num, j] = MathHelperClass.Zero;
		}
		j--;
		for (int i = 0; i < num; i++)
		{
			((ArrayList)this.ArrayList_0[i]).Insert(j, col[i + 1]);
		}
		for (int k = num; k < this.Int_0; k++)
		{
			((ArrayList)this.ArrayList_0[k]).Insert(j, 0);
		}
	}

	// Token: 0x06004F63 RID: 20323 RVA: 0x003C2E14 File Offset: 0x003C1014
	public GClass1009 Inverse()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot invert non-square matrix.");
		}
		MathHelperClass mathHelperClass = this.Determinant();
		if (mathHelperClass == MathHelperClass.Zero)
		{
			throw new InvalidOperationException("Cannot invert (nearly) singular matrix.");
		}
		int int_ = this.Int_1;
		if (int_ == 1)
		{
			return new GClass1009(1.0 / mathHelperClass);
		}
		if (this.IsReal() && this.IsOrthogonal())
		{
			return this.Transpose();
		}
		if (this.IsUnitary())
		{
			return this.ConjTranspose();
		}
		if (this.IsDiagonal())
		{
			GClass1009 gclass = this.DiagVector();
			for (int i = 1; i <= int_; i++)
			{
				gclass[i] = 1.0 / gclass[i];
			}
			return GClass1009.Diag(gclass);
		}
		MathHelperClass[,] array = new MathHelperClass[int_, int_];
		for (int j = 0; j < int_; j++)
		{
			for (int k = 0; k < int_; k++)
			{
				array[j, k] = Math.Pow(-1.0, (double)(j + k)) * this.Minor(k + 1, j + 1).Determinant();
			}
		}
		return new GClass1009(array) / mathHelperClass;
	}

	// Token: 0x06004F64 RID: 20324 RVA: 0x003C2F48 File Offset: 0x003C1148
	public GClass1009 InverseLeverrier()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot invert non-square matrix.");
		}
		int int_ = this.Int_0;
		GClass1009 gclass = GClass1009.Identity(int_);
		GClass1009 gclass2 = gclass;
		MathHelperClass mathHelperClass;
		for (int i = 1; i < int_; i++)
		{
			GClass1009 gclass3 = this * gclass2;
			mathHelperClass = 1.0 / (double)i * gclass3.Trace();
			gclass2 = mathHelperClass * gclass - gclass3;
		}
		mathHelperClass = (this * gclass2).Trace() / (double)int_;
		if (!(mathHelperClass != MathHelperClass.Zero))
		{
			throw new InvalidOperationException("WARNING: Matrix nearly singular or badly scaled.");
		}
		return gclass2 / mathHelperClass;
	}

	// Token: 0x06004F65 RID: 20325 RVA: 0x001ACDF4 File Offset: 0x001AAFF4
	public GClass1009 Minor(int i, int j)
	{
		GClass1009 gclass = this.Clone();
		gclass.DeleteRow(i);
		gclass.DeleteColumn(j);
		return gclass;
	}

	// Token: 0x06004F66 RID: 20326 RVA: 0x003C2FF0 File Offset: 0x003C11F0
	public GClass1009 Clone()
	{
		GClass1009 gclass = new GClass1009();
		gclass.Int_0 = this.Int_0;
		gclass.Int_1 = this.Int_1;
		for (int i = 0; i < this.Int_0; i++)
		{
			gclass.ArrayList_0.Add(((ArrayList)this.ArrayList_0[i]).Clone());
		}
		return gclass;
	}

	// Token: 0x06004F67 RID: 20327 RVA: 0x003C3050 File Offset: 0x003C1250
	public GClass1009 DiagVector()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot get diagonal of non-square matrix.");
		}
		GClass1009 gclass = new GClass1009(this.Int_1, 1);
		for (int i = 1; i <= this.Int_1; i++)
		{
			gclass[i] = this[i, i];
		}
		return gclass;
	}

	// Token: 0x06004F68 RID: 20328 RVA: 0x003C30A0 File Offset: 0x003C12A0
	public GClass1009 Column(int j)
	{
		GClass1009 gclass = new GClass1009(this.Int_0, 1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			gclass[i] = this[i, j];
		}
		return gclass;
	}

	// Token: 0x06004F69 RID: 20329 RVA: 0x003C30DC File Offset: 0x003C12DC
	public GClass1009 Row(int i)
	{
		if (i > 0 && i <= this.Int_0)
		{
			GClass1009 gclass = new GClass1009(this.Int_1, 1);
			for (int j = 1; j <= this.Int_1; j++)
			{
				gclass[j] = this[i, j];
			}
			return gclass;
		}
		throw new ArgumentException("Index exceed matrix dimension.");
	}

	// Token: 0x06004F6A RID: 20330 RVA: 0x003C3134 File Offset: 0x003C1334
	public GClass1009 Transpose()
	{
		GClass1009 gclass = new GClass1009(this.Int_1, this.Int_0);
		for (int i = 1; i <= this.Int_1; i++)
		{
			for (int j = 1; j <= this.Int_0; j++)
			{
				gclass[i, j] = this[j, i];
			}
		}
		return gclass;
	}

	// Token: 0x06004F6B RID: 20331 RVA: 0x003C3188 File Offset: 0x003C1388
	public GClass1009 Conjugate()
	{
		GClass1009 gclass = new GClass1009(this.Int_0, this.Int_1);
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				gclass[i, j] = MathHelperClass.Conj(this[i, j]);
			}
		}
		return gclass;
	}

	// Token: 0x06004F6C RID: 20332 RVA: 0x001ACE0A File Offset: 0x001AB00A
	public GClass1009 ConjTranspose()
	{
		return this.Transpose().Conjugate();
	}

	// Token: 0x06004F6D RID: 20333 RVA: 0x003C31E0 File Offset: 0x003C13E0
	public void LU()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");
		}
		int int_ = this.Int_1;
		for (int i = 1; i <= int_; i++)
		{
			if (this[i, i] == 0.0)
			{
				throw new DivideByZeroException("Warning: Matrix badly scaled or close to singular. Try LUSafe() instead. Check if det != 0.");
			}
			for (int j = 1; j < i; j++)
			{
				for (int k = j + 1; k <= int_; k++)
				{
					this[k, i] -= this[k, j] * this[j, i];
				}
			}
			for (int l = i + 1; l <= int_; l++)
			{
				this[l, i] /= this[i, i];
			}
		}
	}

	// Token: 0x06004F6E RID: 20334 RVA: 0x003C32B8 File Offset: 0x003C14B8
	public GClass1009 LUSafe()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot perform LU-decomposition of non-square matrix.");
		}
		int int_ = this.Int_1;
		GClass1009 gclass = GClass1009.Identity(int_);
		for (int i = 1; i <= int_; i++)
		{
			if (i < int_)
			{
				int num = i;
				for (int j = i + 1; j <= int_; j++)
				{
					if (MathHelperClass.Abs(this[j, i]) > MathHelperClass.Abs(this[num, i]))
					{
						num = j;
					}
				}
				if (num > i)
				{
					gclass.SwapRows(i, num);
					this.SwapRows(i, num);
				}
				if (this[i, i] == 0.0)
				{
					throw new DivideByZeroException("Warning: Matrix close to singular.");
				}
			}
			for (int k = 1; k < i; k++)
			{
				for (int l = k + 1; l <= int_; l++)
				{
					this[l, i] -= this[l, k] * this[k, i];
				}
			}
			for (int m = i + 1; m <= int_; m++)
			{
				this[m, i] /= this[i, i];
			}
		}
		return gclass;
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x003C33F0 File Offset: 0x003C15F0
	public void Cholesky()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot perform Cholesky decomposition of non-square matrix.");
		}
		if (!this.IsSPD())
		{
			throw new InvalidOperationException("Cannot perform Cholesky decomposition of matrix not being symmetric positive definite.");
		}
		int int_ = this.Int_0;
		for (int i = 1; i < int_; i++)
		{
			this[i, i] = MathHelperClass.Sqrt(this[i, i]);
			for (int j = 1; j <= int_ - i; j++)
			{
				this[i + j, i] = this[i + j, i] / this[i, i];
			}
			for (int k = i + 1; k <= int_; k++)
			{
				for (int l = 0; l <= int_ - k; l++)
				{
					this[k + l, k] = this[k + l, k] - this[k + l, i] * this[k, i];
				}
			}
		}
		this[int_, int_] = MathHelperClass.Sqrt(this[int_, int_]);
	}

	// Token: 0x06004F70 RID: 20336 RVA: 0x003C34E8 File Offset: 0x003C16E8
	public void CholeskyUndo()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot undo cholesky decomposition on non-square matrix.");
		}
		this[1, 1] = this.method_4(this[1, 1]);
		for (int i = 2; i <= this.Int_0; i++)
		{
			MathHelperClass mathHelperClass = MathHelperClass.Zero;
			for (int j = 1; j <= i - 1; j++)
			{
				mathHelperClass += this.method_4(this[i, j]);
			}
			this[i, i] = this.method_4(this[i, i]) + mathHelperClass;
		}
		this.SymmetrizeDown();
	}

	// Token: 0x06004F71 RID: 20337 RVA: 0x003C357C File Offset: 0x003C177C
	public void ForwardInsertion(GClass1009 b)
	{
		if (!this.IsLowerTriangular())
		{
			throw new InvalidOperationException("Cannot perform forward insertion for matrix not being lower triangular.");
		}
		if (this.DiagProd() == 0.0)
		{
			throw new InvalidOperationException("Warning: Matrix is nearly singular.");
		}
		int int_ = this.Int_0;
		if (b.VectorLength() != int_)
		{
			throw new ArgumentException("Parameter must vector of the same height as matrix.");
		}
		int i2;
		for (int i = 1; i <= int_ - 1; i++)
		{
			i2 = i;
			b[i2] /= this[i, i];
			for (int j = 1; j <= int_ - i; j++)
			{
				i2 = i + j;
				b[i2] -= b[i] * this[i + j, i];
			}
		}
		i2 = int_;
		b[i2] /= this[int_, int_];
	}

	// Token: 0x06004F72 RID: 20338 RVA: 0x003C3668 File Offset: 0x003C1868
	public void BackwardInsertion(GClass1009 b)
	{
		if (!this.IsUpperTriangular())
		{
			throw new InvalidOperationException("Cannot perform backward insertion for matrix not being upper triangular.");
		}
		if (this.DiagProd() == 0.0)
		{
			throw new InvalidOperationException("Warning: Matrix is nearly singular.");
		}
		int int_ = this.Int_0;
		if (b.VectorLength() != int_)
		{
			throw new ArgumentException("Parameter must vector of the same height as matrix.");
		}
		for (int i = int_; i >= 2; i--)
		{
			int i2 = i;
			b[i2] /= this[i, i];
			for (int j = 1; j <= i - 1; j++)
			{
				i2 = j;
				b[i2] -= b[i] * this[j, i];
			}
		}
		b[1] = b[1] / this[1, 1];
	}

	// Token: 0x06004F73 RID: 20339 RVA: 0x003C374C File Offset: 0x003C194C
	public void SymmetrizeDown()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot symmetrize non-square matrix.");
		}
		for (int i = 1; i <= this.Int_1; i++)
		{
			for (int j = i + 1; j <= this.Int_1; j++)
			{
				this[j, i] = this[i, j];
			}
		}
	}

	// Token: 0x06004F74 RID: 20340 RVA: 0x003C37A0 File Offset: 0x003C19A0
	public void SymmetrizeUp()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot symmetrize non-square matrix.");
		}
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = i + 1; j <= this.Int_1; j++)
			{
				this[i, j] = this[j, i];
			}
		}
	}

	// Token: 0x06004F75 RID: 20341 RVA: 0x003C37F4 File Offset: 0x003C19F4
	public GClass1009[] QRGramSchmidt()
	{
		int int_ = this.Int_0;
		int int_2 = this.Int_1;
		GClass1009 gclass = this.Clone();
		GClass1009 gclass2 = new GClass1009(int_, int_2);
		GClass1009 gclass3 = new GClass1009(int_2, int_2);
		for (int i = 1; i <= int_; i++)
		{
			gclass2[i, 1] = gclass[i, 1];
		}
		gclass3[1, 1] = MathHelperClass.One;
		for (int j = 1; j <= int_2; j++)
		{
			gclass3[j, j] = new MathHelperClass(gclass.Column(j).Norm());
			for (int k = 1; k <= int_; k++)
			{
				gclass2[k, j] = gclass[k, j] / gclass3[j, j];
			}
			for (int l = j + 1; l <= int_2; l++)
			{
				gclass3[j, l] = GClass1009.Dot(gclass2.Column(j), gclass.Column(l));
				for (int m = 1; m <= int_; m++)
				{
					gclass[m, l] -= gclass2[m, j] * gclass3[j, l];
				}
			}
		}
		return new GClass1009[]
		{
			gclass2,
			gclass3
		};
	}

	// Token: 0x06004F76 RID: 20342 RVA: 0x001ACE17 File Offset: 0x001AB017
	public GClass1009 Eigenvalues()
	{
		return this.QRIterationBasic(40).DiagVector();
	}

	// Token: 0x06004F77 RID: 20343 RVA: 0x001ACE26 File Offset: 0x001AB026
	public GClass1009 Eigenvector(MathHelperClass eigenvalue)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004F78 RID: 20344 RVA: 0x003C3944 File Offset: 0x003C1B44
	public GClass1009 SolveCG(GClass1009 b)
	{
		if (!this.IsSPD())
		{
			throw new InvalidOperationException("CG method only works for spd matrices.");
		}
		if (!this.IsReal())
		{
			throw new InvalidOperationException("CG method only works for real matrices.");
		}
		int int_ = this.Int_0;
		int num = 150;
		GClass1009 gclass = GClass1009.Ones(int_, 1);
		GClass1009 gclass2 = b - this * gclass;
		GClass1009 gclass3 = gclass2;
		double num2 = gclass2.Norm();
		num2 *= num2;
		double num3 = 1E-12;
		GClass1009 gclass4 = GClass1009.Zeros(int_, 1);
		if (num2 <= num3)
		{
			return gclass;
		}
		for (int i = 0; i < num; i++)
		{
			gclass4 = this * gclass3;
			double re = GClass1009.Dot(gclass4, gclass3).Re;
			if (Math.Abs(re) <= num3)
			{
				return gclass;
			}
			double x = num2 / re;
			gclass += x * gclass3;
			gclass2 -= x * gclass4;
			double num4 = num2;
			num2 = gclass2.Norm();
			num2 *= num2;
			if (num2 <= num3)
			{
				return gclass;
			}
			gclass3 = gclass2 + num2 / num4 * gclass3;
		}
		return gclass;
	}

	// Token: 0x06004F79 RID: 20345 RVA: 0x003C3A60 File Offset: 0x003C1C60
	public GClass1009 QRIterationBasic(int max_iterations)
	{
		if (!this.IsReal())
		{
			throw new InvalidOperationException("Basic QR iteration is possible only for real matrices.");
		}
		GClass1009 gclass = this.Clone();
		GClass1009[] array = new GClass1009[2];
		for (int i = 0; i < max_iterations; i++)
		{
			array = gclass.QRGramSchmidt();
			gclass = array[1] * array[0];
		}
		return gclass;
	}

	// Token: 0x06004F7A RID: 20346 RVA: 0x003C3AB0 File Offset: 0x003C1CB0
	public GClass1009 QRIterationHessenberg(int max_iterations)
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot perform QR iteration of non-square matrix.");
		}
		int rowCount = this.RowCount;
		GClass1009 gclass = this.HessenbergHouseholder()[0];
		for (int i = 1; i <= max_iterations; i++)
		{
			GClass1009[] array = gclass.QRGivens();
			gclass = array[1];
			for (int j = 1; j <= rowCount - 1; j++)
			{
				gclass.Gacol(array[2][j], array[3][j], 1, j + 1, j, j + 1);
			}
		}
		return gclass;
	}

	// Token: 0x06004F7B RID: 20347 RVA: 0x003C3B30 File Offset: 0x003C1D30
	public GClass1009[] QRGivens()
	{
		GClass1009 gclass = this.Clone();
		int columnCount = gclass.ColumnCount;
		GClass1009 gclass2 = GClass1009.Zeros(columnCount - 1, 1);
		GClass1009 gclass3 = GClass1009.Zeros(columnCount - 1, 1);
		for (int i = 1; i <= columnCount - 1; i++)
		{
			MathHelperClass[] array = this.method_2(gclass[i, i], gclass[i + 1, i]);
			gclass2[i] = array[0];
			gclass3[i] = array[1];
			this.method_1(gclass2[i], gclass3[i], 1, i + 1, i, i + 1);
		}
		return new GClass1009[]
		{
			this.method_0(gclass2, gclass3, columnCount),
			gclass,
			gclass2,
			gclass3
		};
	}

	// Token: 0x06004F7C RID: 20348 RVA: 0x003C3BE8 File Offset: 0x003C1DE8
	public GClass1009 method_0(GClass1009 c, GClass1009 s, int n)
	{
		int num = n - 1;
		int num2 = n - 2;
		GClass1009 gclass = GClass1009.Eye(n);
		gclass[num, num] = c[num];
		gclass[n, n] = c[num];
		gclass[num, n] = s[num];
		gclass[n, num] = -s[num];
		for (int i = num2; i >= 1; i--)
		{
			int num3 = i + 1;
			gclass[i, i] = c[i];
			gclass[num3, i] = -s[i];
			GClass1009 a = gclass.Extract(num3, num3, num3, n);
			gclass.Insert(i, num3, s[i] * a);
			gclass.Insert(num3, num3, c[i] * a);
		}
		return gclass;
	}

	// Token: 0x06004F7D RID: 20349 RVA: 0x003C3CB0 File Offset: 0x003C1EB0
	public void method_1(MathHelperClass c, MathHelperClass s, int i, int k, int j1, int j2)
	{
		for (int l = j1; l <= j2; l++)
		{
			MathHelperClass b = this[i, l];
			MathHelperClass b2 = this[k, l];
			this[i, l] = c * b - s * b2;
			this[k, l] = s * b + c * b2;
		}
	}

	// Token: 0x06004F7E RID: 20350 RVA: 0x003C3D18 File Offset: 0x003C1F18
	public void Gacol(MathHelperClass c, MathHelperClass s, int j1, int j2, int i, int k)
	{
		for (int l = j1; l <= j2; l++)
		{
			MathHelperClass b = this[l, i];
			MathHelperClass b2 = this[l, k];
			this[l, i] = c * b - s * b2;
			this[l, k] = s * b + c * b2;
		}
	}

	// Token: 0x06004F7F RID: 20351 RVA: 0x003C3D80 File Offset: 0x003C1F80
	public MathHelperClass[] method_2(MathHelperClass xi, MathHelperClass xk)
	{
		MathHelperClass mathHelperClass = MathHelperClass.Zero;
		MathHelperClass mathHelperClass2 = MathHelperClass.Zero;
		if (xk == 0.0)
		{
			mathHelperClass = MathHelperClass.One;
		}
		else if (MathHelperClass.Abs(xk) > MathHelperClass.Abs(xi))
		{
			MathHelperClass mathHelperClass3 = -xi / xk;
			mathHelperClass2 = 1.0 / MathHelperClass.Sqrt(1.0 + mathHelperClass3 * mathHelperClass3);
			mathHelperClass = mathHelperClass2 * mathHelperClass3;
		}
		else
		{
			MathHelperClass mathHelperClass4 = -xk / xi;
			mathHelperClass = 1.0 / MathHelperClass.Sqrt(1.0 + mathHelperClass4 * mathHelperClass4);
			mathHelperClass2 = mathHelperClass * mathHelperClass4;
		}
		return new MathHelperClass[]
		{
			mathHelperClass,
			mathHelperClass2
		};
	}

	// Token: 0x06004F80 RID: 20352 RVA: 0x003C3E50 File Offset: 0x003C2050
	public MathHelperClass Determinant()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot calc determinant of non-square matrix.");
		}
		if (this.Int_1 == 1)
		{
			return this[1, 1];
		}
		if (this.IsTrapeze())
		{
			return this.DiagProd();
		}
		GClass1009 gclass = this.Clone();
		return gclass.LUSafe().Signum() * gclass.DiagProd();
	}

	// Token: 0x06004F81 RID: 20353 RVA: 0x001ACE2D File Offset: 0x001AB02D
	public double ColumnSumNorm()
	{
		return this.TaxiNorm();
	}

	// Token: 0x06004F82 RID: 20354 RVA: 0x001ACE35 File Offset: 0x001AB035
	public double RowSumNorm()
	{
		return this.MaxNorm();
	}

	// Token: 0x06004F83 RID: 20355 RVA: 0x003C3EB0 File Offset: 0x003C20B0
	public MathHelperClass Permanent()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot compute permanent of non-square matrix.");
		}
		if (this.HasZeroRowOrColumn())
		{
			return MathHelperClass.Zero;
		}
		if (this == GClass1009.Ones(this.Int_0))
		{
			return new MathHelperClass(this.method_3(this.Int_0));
		}
		if (this.IsPermutation())
		{
			return MathHelperClass.One;
		}
		MathHelperClass mathHelperClass = MathHelperClass.Zero;
		int minRow = this.GetMinRow();
		int minColumn = this.GetMinColumn();
		if (this.AbsRowSum(minRow) < this.AbsColumnSum(minColumn))
		{
			for (int i = 1; i <= this.Int_1; i++)
			{
				if (this[minRow, i] != 0.0)
				{
					mathHelperClass += this[minRow, i] * this.Minor(minRow, i).Permanent();
				}
			}
		}
		else
		{
			for (int j = 1; j <= this.Int_0; j++)
			{
				if (this[j, minColumn] != 0.0)
				{
					mathHelperClass += this[j, minColumn] * this.Minor(j, minColumn).Permanent();
				}
			}
		}
		return mathHelperClass;
	}

	// Token: 0x06004F84 RID: 20356 RVA: 0x003C3FD4 File Offset: 0x003C21D4
	public int GetMinRow()
	{
		double num = this.AbsRowSum(1);
		int result = 1;
		for (int i = 2; i <= this.Int_0; i++)
		{
			double num2 = this.AbsRowSum(i);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06004F85 RID: 20357 RVA: 0x003C4010 File Offset: 0x003C2210
	public int GetMinColumn()
	{
		double num = this.AbsColumnSum(1);
		int result = 1;
		for (int i = 2; i <= this.Int_1; i++)
		{
			double num2 = this.AbsColumnSum(i);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06004F86 RID: 20358 RVA: 0x003C404C File Offset: 0x003C224C
	public double method_3(int x)
	{
		double num = 1.0;
		for (int i = 2; i <= x; i++)
		{
			num *= (double)i;
		}
		return num;
	}

	// Token: 0x06004F87 RID: 20359 RVA: 0x003C4078 File Offset: 0x003C2278
	public double Signum()
	{
		double num = 1.0;
		int int_ = this.Int_0;
		int num2 = 0;
		for (int i = 1; i < int_; i++)
		{
			double num3 = 1.0;
			while (num3 < (double)int_ && this[i, (int)num3] != MathHelperClass.One)
			{
				num2 = num2++;
				num3 += 1.0;
			}
			for (int j = i + 1; j <= int_; j++)
			{
				double num4 = 1.0;
				while (num4 <= (double)int_ && this[j, (int)num4] != MathHelperClass.One)
				{
					num4 += 1.0;
				}
				num *= (num3 - num4) / (double)(i - j);
			}
		}
		return num;
	}

	// Token: 0x06004F88 RID: 20360 RVA: 0x001ACE3D File Offset: 0x001AB03D
	public double Condition()
	{
		return this.TaxiNorm() * this.Inverse().TaxiNorm();
	}

	// Token: 0x06004F89 RID: 20361 RVA: 0x001ACE51 File Offset: 0x001AB051
	public double Condition(int p)
	{
		return this.PNorm((double)p) * this.Inverse().PNorm((double)p);
	}

	// Token: 0x06004F8A RID: 20362 RVA: 0x001ACE69 File Offset: 0x001AB069
	public double ConditionFro()
	{
		return this.FrobeniusNorm() * this.Inverse().FrobeniusNorm();
	}

	// Token: 0x06004F8B RID: 20363 RVA: 0x003C4140 File Offset: 0x003C2340
	public double PNorm(double p)
	{
		if (p <= 0.0)
		{
			throw new ArgumentException("Argument must be greater than zero.");
		}
		if (p == 1.0)
		{
			return this.TaxiNorm();
		}
		if (p == double.PositiveInfinity)
		{
			return this.MaxNorm();
		}
		int num = this.VectorLength();
		if (num == 0)
		{
			throw new InvalidOperationException("Cannot calc p-norm of matrix.");
		}
		double num2 = 0.0;
		for (int i = 1; i <= num; i++)
		{
			num2 += Math.Pow(MathHelperClass.Abs(this[i]), p);
		}
		return Math.Pow(num2, 1.0 / p);
	}

	// Token: 0x06004F8C RID: 20364 RVA: 0x001ACE7D File Offset: 0x001AB07D
	public double Norm()
	{
		return this.PNorm(2.0);
	}

	// Token: 0x06004F8D RID: 20365 RVA: 0x003C41DC File Offset: 0x003C23DC
	public double FrobeniusNorm()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot compute frobenius norm of non-square matrix.");
		}
		int int_ = this.Int_1;
		double num = 0.0;
		for (int i = 1; i <= int_; i++)
		{
			for (int j = 1; j <= int_; j++)
			{
				num += (this[i, j] * MathHelperClass.Conj(this[i, j])).Re;
			}
		}
		return Math.Sqrt(num);
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x003C4250 File Offset: 0x003C2450
	public double TaxiNorm()
	{
		double num = 0.0;
		int num2 = this.VectorLength();
		if (num2 != 0)
		{
			for (int i = 1; i <= num2; i++)
			{
				num += MathHelperClass.Abs(this[i]);
			}
		}
		else
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				double num3 = this.AbsColumnSum(j);
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x003C42C0 File Offset: 0x003C24C0
	public double MaxNorm()
	{
		double num = 0.0;
		int num2 = this.VectorLength();
		if (num2 != 0)
		{
			for (int i = 1; i <= num2; i++)
			{
				double num3 = MathHelperClass.Abs(this[i]);
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		else
		{
			for (int j = 1; j <= this.Int_0; j++)
			{
				double num3 = this.AbsRowSum(j);
				if (num3 > num)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x003C4334 File Offset: 0x003C2534
	public MathHelperClass ColumnSum(int j)
	{
		if (j > 0 && j <= this.Int_1)
		{
			MathHelperClass mathHelperClass = MathHelperClass.Zero;
			j--;
			for (int i = 0; i < this.Int_0; i++)
			{
				mathHelperClass += (MathHelperClass)((ArrayList)this.ArrayList_0[i])[j];
			}
			return mathHelperClass;
		}
		throw new ArgumentException("Index out of range.");
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x003C43A0 File Offset: 0x003C25A0
	public double AbsColumnSum(int j)
	{
		if (j > 0 && j <= this.Int_1)
		{
			double num = 0.0;
			for (int i = 1; i <= this.Int_0; i++)
			{
				num += MathHelperClass.Abs(this[i, j]);
			}
			return num;
		}
		throw new ArgumentException("Index out of range.");
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x003C43F4 File Offset: 0x003C25F4
	public MathHelperClass RowSum(int i)
	{
		if (i > 0 && i <= this.Int_0)
		{
			MathHelperClass mathHelperClass = MathHelperClass.Zero;
			ArrayList arrayList = (ArrayList)this.ArrayList_0[i - 1];
			for (int j = 0; j < this.Int_1; j++)
			{
				mathHelperClass += (MathHelperClass)arrayList[j];
			}
			return mathHelperClass;
		}
		throw new ArgumentException("Index out of range.");
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x003C445C File Offset: 0x003C265C
	public double AbsRowSum(int i)
	{
		if (i > 0 && i <= this.Int_0)
		{
			double num = 0.0;
			for (int j = 1; j <= this.Int_1; j++)
			{
				num += MathHelperClass.Abs(this[i, j]);
			}
			return num;
		}
		throw new ArgumentException("Index out of range.");
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x003C44B0 File Offset: 0x003C26B0
	public MathHelperClass DiagProd()
	{
		MathHelperClass mathHelperClass = MathHelperClass.One;
		int num = Math.Min(this.Int_0, this.Int_1);
		for (int i = 1; i <= num; i++)
		{
			mathHelperClass *= this[i, i];
		}
		return mathHelperClass;
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x003C44F4 File Offset: 0x003C26F4
	public MathHelperClass Trace()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Cannot calc trace of non-square matrix.");
		}
		MathHelperClass mathHelperClass = MathHelperClass.Zero;
		for (int i = 1; i <= this.Int_0; i++)
		{
			mathHelperClass += this[i, i];
		}
		return mathHelperClass;
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x001ACE8E File Offset: 0x001AB08E
	public MathHelperClass method_4(MathHelperClass x)
	{
		return x * x;
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x001ACE97 File Offset: 0x001AB097
	public bool IsNormal()
	{
		return this * this.ConjTranspose() == this.ConjTranspose() * this;
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x001ACEB6 File Offset: 0x001AB0B6
	public bool IsUnitary()
	{
		return this.IsSquare() && this.ConjTranspose() * this == GClass1009.Identity(this.Int_0);
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x001ACEDE File Offset: 0x001AB0DE
	public bool IsHermitian()
	{
		return this.IsSquare() && this.ConjTranspose() == this;
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x003C453C File Offset: 0x003C273C
	public bool IsReal()
	{
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				if (!this[i, j].IsReal())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x001ACEF6 File Offset: 0x001AB0F6
	public bool IsSymmetricPositiveDefinite()
	{
		return this.IsSymmetric() && this.Definiteness() == GClass1009.DefinitenessType.PositiveDefinite;
	}

	// Token: 0x06004F9C RID: 20380 RVA: 0x001ACF0B File Offset: 0x001AB10B
	public bool IsSPD()
	{
		return this.IsSymmetricPositiveDefinite();
	}

	// Token: 0x06004F9D RID: 20381 RVA: 0x003C4580 File Offset: 0x003C2780
	public GClass1009.DefinitenessType Definiteness()
	{
		if (!this.IsSquare())
		{
			throw new InvalidOperationException("Definiteness undefined for non-square matrices.");
		}
		if (this == GClass1009.Zeros(this.Int_0, this.Int_1))
		{
			return GClass1009.DefinitenessType.Indefinite;
		}
		if (!this.IsSymmetric())
		{
			throw new InvalidOperationException("This test works only for symmetric matrices.");
		}
		if (!this.IsReal())
		{
			throw new InvalidOperationException("This test only works for real matrices.");
		}
		int int_ = this.Int_0;
		GClass1009[] array = new GClass1009[int_ + 1];
		for (int i = 0; i <= int_; i++)
		{
			array[i] = GClass1009.Zeros(int_, 1);
		}
		array[1] = this.Column(1);
		for (int j = 2; j <= int_; j++)
		{
			GClass1009 gclass = this.Column(j);
			GClass1009 gclass2 = GClass1009.Zeros(int_, 1);
			for (int k = 1; k < j; k++)
			{
				gclass2 += array[k] * GClass1009.Dot(gclass, this * array[k]) / GClass1009.Dot(array[k], this * array[k]);
			}
			array[j] = gclass - gclass2;
		}
		bool flag = true;
		for (int l = 1; l < int_; l++)
		{
			MathHelperClass mathHelperClass = GClass1009.Dot(array[l], this * array[l]) * GClass1009.Dot(array[l + 1], this * array[l + 1]);
			if (mathHelperClass == 0.0)
			{
				flag = false;
			}
			else if (mathHelperClass.Re < 0.0)
			{
				return GClass1009.DefinitenessType.Indefinite;
			}
		}
		if (GClass1009.Dot(array[1], this * array[1]).Re >= 0.0)
		{
			if (flag)
			{
				return GClass1009.DefinitenessType.PositiveDefinite;
			}
			return GClass1009.DefinitenessType.PositiveSemidefinite;
		}
		else
		{
			if (flag)
			{
				return GClass1009.DefinitenessType.NegativeDefinite;
			}
			return GClass1009.DefinitenessType.NegativeSemidefinite;
		}
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x003C472C File Offset: 0x003C292C
	public bool HasZeroRowOrColumn()
	{
		for (int i = 1; i <= this.Int_0; i++)
		{
			if (this.AbsRowSum(i) == 0.0)
			{
				return true;
			}
		}
		for (int j = 1; j <= this.Int_1; j++)
		{
			if (this.AbsColumnSum(j) == 0.0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x003C4788 File Offset: 0x003C2988
	public bool IsZeroOneMatrix()
	{
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				if (this[i, j] != MathHelperClass.Zero && this[i, j] != MathHelperClass.One)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x001ACF13 File Offset: 0x001AB113
	public bool IsPermutation()
	{
		return !this.IsSquare() && this.IsZeroOneMatrix() && this.IsInvolutary();
	}

	// Token: 0x06004FA1 RID: 20385 RVA: 0x001ACF2D File Offset: 0x001AB12D
	public bool IsDiagonal()
	{
		return this.Clone() - GClass1009.Diag(this.DiagVector()) == GClass1009.Zeros(this.Int_0, this.Int_1);
	}

	// Token: 0x06004FA2 RID: 20386 RVA: 0x001ACF5B File Offset: 0x001AB15B
	public int VectorLength()
	{
		if (this.Int_1 > 1 && this.Int_0 > 1)
		{
			return 0;
		}
		return Math.Max(this.Int_1, this.Int_0);
	}

	// Token: 0x06004FA3 RID: 20387 RVA: 0x001ACF82 File Offset: 0x001AB182
	public bool IsSquare()
	{
		return this.Int_1 == this.Int_0;
	}

	// Token: 0x06004FA4 RID: 20388 RVA: 0x001ACF92 File Offset: 0x001AB192
	public bool IsInvolutary()
	{
		return this * this == GClass1009.Identity(this.Int_0);
	}

	// Token: 0x06004FA5 RID: 20389 RVA: 0x003C47E4 File Offset: 0x003C29E4
	public bool IsSymmetric()
	{
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				if (this[i, j] != this[j, i])
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004FA6 RID: 20390 RVA: 0x001ACFAB File Offset: 0x001AB1AB
	public bool IsOrthogonal()
	{
		return this.IsSquare() && this * this.Transpose() == GClass1009.Identity(this.Int_0);
	}

	// Token: 0x06004FA7 RID: 20391 RVA: 0x001ACFD3 File Offset: 0x001AB1D3
	public bool IsTrapeze()
	{
		return this.IsUpperTrapeze() || this.IsLowerTrapeze();
	}

	// Token: 0x06004FA8 RID: 20392 RVA: 0x001ACFE5 File Offset: 0x001AB1E5
	public bool IsTriangular()
	{
		return this.IsLowerTriangular() || this.IsUpperTriangular();
	}

	// Token: 0x06004FA9 RID: 20393 RVA: 0x001ACFF7 File Offset: 0x001AB1F7
	public bool IsUpperTriangular()
	{
		return this.IsSquare() && this.IsUpperTrapeze();
	}

	// Token: 0x06004FAA RID: 20394 RVA: 0x001AD009 File Offset: 0x001AB209
	public bool IsLowerTriangular()
	{
		return this.IsSquare() && this.IsLowerTrapeze();
	}

	// Token: 0x06004FAB RID: 20395 RVA: 0x003C4830 File Offset: 0x003C2A30
	public bool IsUpperTrapeze()
	{
		for (int i = 1; i <= this.Int_1; i++)
		{
			for (int j = i + 1; j <= this.Int_0; j++)
			{
				if (this[j, i] != 0.0)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004FAC RID: 20396 RVA: 0x003C487C File Offset: 0x003C2A7C
	public bool IsLowerTrapeze()
	{
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = i + 1; j <= this.Int_1; j++)
			{
				if (this[i, j] != 0.0)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06004FAD RID: 20397 RVA: 0x003C48C8 File Offset: 0x003C2AC8
	public override string ToString()
	{
		string text = "";
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				MathHelperClass mathHelperClass = this[i, j];
				if (!double.IsPositiveInfinity(mathHelperClass.Re) && !double.IsNegativeInfinity(mathHelperClass.Re) && !double.IsPositiveInfinity(mathHelperClass.Im) && !double.IsNegativeInfinity(mathHelperClass.Im))
				{
					if (!double.IsNaN(mathHelperClass.Re) && !double.IsNaN(mathHelperClass.Im))
					{
						text += mathHelperClass.ToString();
					}
					else
					{
						text += "?";
					}
				}
				else
				{
					text += "oo";
				}
				text += ";\t";
			}
			text = text + "\\" + Environment.NewLine;
		}
		return text;
	}

	// Token: 0x06004FAE RID: 20398 RVA: 0x003C49A8 File Offset: 0x003C2BA8
	public string ToString(string format)
	{
		string text = "";
		for (int i = 1; i <= this.Int_0; i++)
		{
			for (int j = 1; j <= this.Int_1; j++)
			{
				MathHelperClass mathHelperClass = this[i, j];
				if (!double.IsPositiveInfinity(mathHelperClass.Re) && !double.IsNegativeInfinity(mathHelperClass.Re) && !double.IsPositiveInfinity(mathHelperClass.Im) && !double.IsNegativeInfinity(mathHelperClass.Im))
				{
					if (!double.IsNaN(mathHelperClass.Re) && !double.IsNaN(mathHelperClass.Im))
					{
						text += mathHelperClass.ToString(format);
					}
					else
					{
						text += "?";
					}
				}
				else
				{
					text += "oo";
				}
				text += ";\t";
			}
			text = text + "\\" + Environment.NewLine;
		}
		return text;
	}

	// Token: 0x06004FAF RID: 20399 RVA: 0x001AD01B File Offset: 0x001AB21B
	public override bool Equals(object obj)
	{
		return obj.ToString() == this.ToString();
	}

	// Token: 0x06004FB0 RID: 20400 RVA: 0x001AD02E File Offset: 0x001AB22E
	public override int GetHashCode()
	{
		return -1;
	}

	// Token: 0x06004FB1 RID: 20401 RVA: 0x003C4A88 File Offset: 0x003C2C88
	public static bool operator ==(GClass1009 A, GClass1009 B)
	{
		if (A.RowCount == B.RowCount)
		{
			if (A.ColumnCount == B.ColumnCount)
			{
				for (int i = 1; i <= A.RowCount; i++)
				{
					for (int j = 1; j <= A.ColumnCount; j++)
					{
						if (A[i, j] != B[i, j])
						{
							return false;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004FB2 RID: 20402 RVA: 0x001AD031 File Offset: 0x001AB231
	public static bool operator !=(GClass1009 A, GClass1009 B)
	{
		return !(A == B);
	}

	// Token: 0x06004FB3 RID: 20403 RVA: 0x003C4AF4 File Offset: 0x003C2CF4
	public static GClass1009 operator +(GClass1009 A, GClass1009 B)
	{
		if (A.RowCount == B.RowCount)
		{
			if (A.ColumnCount == B.ColumnCount)
			{
				for (int i = 1; i <= A.RowCount; i++)
				{
					for (int j = 1; j <= A.ColumnCount; j++)
					{
						int i2 = i;
						int j2 = j;
						A[i2, j2] += B[i, j];
					}
				}
				return A;
			}
		}
		throw new ArgumentException("Matrices must be of the same dimension.");
	}

	// Token: 0x06004FB4 RID: 20404 RVA: 0x003C4B78 File Offset: 0x003C2D78
	public static GClass1009 operator -(GClass1009 A, GClass1009 B)
	{
		if (A.RowCount == B.RowCount)
		{
			if (A.ColumnCount == B.ColumnCount)
			{
				for (int i = 1; i <= A.RowCount; i++)
				{
					for (int j = 1; j <= A.ColumnCount; j++)
					{
						int i2 = i;
						int j2 = j;
						A[i2, j2] -= B[i, j];
					}
				}
				return A;
			}
		}
		throw new ArgumentException("Matrices must be of the same dimension.");
	}

	// Token: 0x06004FB5 RID: 20405 RVA: 0x003C4BFC File Offset: 0x003C2DFC
	public static GClass1009 operator -(GClass1009 A)
	{
		for (int i = 1; i <= A.RowCount; i++)
		{
			for (int j = 1; j <= A.ColumnCount; j++)
			{
				A[i, j] = -A[i, j];
			}
		}
		return A;
	}

	// Token: 0x06004FB6 RID: 20406 RVA: 0x003C4C44 File Offset: 0x003C2E44
	public static GClass1009 operator *(GClass1009 A, GClass1009 B)
	{
		if (A.ColumnCount != B.RowCount)
		{
			throw new ArgumentException("Inner matrix dimensions must agree.");
		}
		GClass1009 gclass = new GClass1009(A.RowCount, B.ColumnCount);
		for (int i = 1; i <= A.RowCount; i++)
		{
			for (int j = 1; j <= B.ColumnCount; j++)
			{
				gclass[i, j] = GClass1009.Dot(A.Row(i), B.Column(j));
			}
		}
		return gclass;
	}

	// Token: 0x06004FB7 RID: 20407 RVA: 0x003C4CBC File Offset: 0x003C2EBC
	public static GClass1009 operator *(GClass1009 A, MathHelperClass x)
	{
		GClass1009 gclass = new GClass1009(A.Int_0, A.Int_1);
		for (int i = 1; i <= A.RowCount; i++)
		{
			for (int j = 1; j <= A.ColumnCount; j++)
			{
				gclass[i, j] = A[i, j] * x;
			}
		}
		return gclass;
	}

	// Token: 0x06004FB8 RID: 20408 RVA: 0x003C4D14 File Offset: 0x003C2F14
	public static GClass1009 operator *(MathHelperClass x, GClass1009 A)
	{
		GClass1009 gclass = new GClass1009(A.RowCount, A.ColumnCount);
		for (int i = 1; i <= A.RowCount; i++)
		{
			for (int j = 1; j <= A.ColumnCount; j++)
			{
				gclass[i, j] = A[i, j] * x;
			}
		}
		return gclass;
	}

	// Token: 0x06004FB9 RID: 20409 RVA: 0x001AD03D File Offset: 0x001AB23D
	public static GClass1009 operator *(GClass1009 A, double x)
	{
		return new MathHelperClass(x) * A;
	}

	// Token: 0x06004FBA RID: 20410 RVA: 0x001AD04B File Offset: 0x001AB24B
	public static GClass1009 operator *(double x, GClass1009 A)
	{
		return new MathHelperClass(x) * A;
	}

	// Token: 0x06004FBB RID: 20411 RVA: 0x001AD059 File Offset: 0x001AB259
	public static GClass1009 operator /(GClass1009 A, MathHelperClass x)
	{
		return 1.0 / x * A;
	}

	// Token: 0x06004FBC RID: 20412 RVA: 0x001AD070 File Offset: 0x001AB270
	public static GClass1009 operator /(GClass1009 A, double x)
	{
		return new MathHelperClass(1.0 / x) * A;
	}

	// Token: 0x06004FBD RID: 20413 RVA: 0x003C4D6C File Offset: 0x003C2F6C
	public static GClass1009 operator ^(GClass1009 A, int k)
	{
		if (k < 0)
		{
			if (A.IsSquare())
			{
				return A.InverseLeverrier() ^ -k;
			}
			throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
		}
		else if (k == 0)
		{
			if (A.IsSquare())
			{
				return GClass1009.Identity(A.RowCount);
			}
			throw new InvalidOperationException("Cannot take non-square matrix to the power of zero.");
		}
		else
		{
			if (k != 1)
			{
				GClass1009 gclass = A;
				for (int i = 1; i < k; i++)
				{
					gclass *= A;
				}
				return gclass;
			}
			if (A.IsSquare())
			{
				return A;
			}
			throw new InvalidOperationException("Cannot take non-square matrix to the power of one.");
		}
	}

	// Token: 0x17000B94 RID: 2964
	public virtual MathHelperClass this[int i, int j]
	{
		get
		{
			if (i <= 0 || i > this.Int_0 || j <= 0 || j > this.Int_1)
			{
				throw new ArgumentOutOfRangeException("Indices must not exceed size of matrix.");
			}
			return (MathHelperClass)((ArrayList)this.ArrayList_0[i - 1])[j - 1];
		}
		set
		{
			if (i > 0 && j > 0)
			{
				if (i > this.Int_0)
				{
					for (int k = 0; k < i - this.Int_0; k++)
					{
						this.ArrayList_0.Add(new ArrayList(this.Int_1));
						for (int l = 0; l < this.Int_1; l++)
						{
							((ArrayList)this.ArrayList_0[this.Int_0 + k]).Add(MathHelperClass.Zero);
						}
					}
					this.Int_0 = i;
				}
				if (j > this.Int_1)
				{
					for (int m = 0; m < this.Int_0; m++)
					{
						for (int n = 0; n < j - this.Int_1; n++)
						{
							((ArrayList)this.ArrayList_0[m]).Add(MathHelperClass.Zero);
						}
					}
					this.Int_1 = j;
				}
				((ArrayList)this.ArrayList_0[i - 1])[j - 1] = value;
				return;
			}
			throw new ArgumentOutOfRangeException("Indices must be real positive.");
		}
	}

	// Token: 0x17000B95 RID: 2965
	public virtual MathHelperClass this[int i]
	{
		get
		{
			if (this.RowCount == 1)
			{
				return (MathHelperClass)((ArrayList)this.ArrayList_0[0])[i - 1];
			}
			if (this.ColumnCount == 1)
			{
				return (MathHelperClass)((ArrayList)this.ArrayList_0[i - 1])[0];
			}
			throw new InvalidOperationException("General matrix acces requires double indexing.");
		}
		set
		{
			if (this.Int_0 == 1)
			{
				if (i > this.Int_1)
				{
					for (int j = 0; j < i - this.Int_1; j++)
					{
						((ArrayList)this.ArrayList_0[0]).Add(MathHelperClass.Zero);
					}
					this.Int_1 = i;
				}
				((ArrayList)this.ArrayList_0[0])[i - 1] = value;
				return;
			}
			if (this.Int_1 == 1)
			{
				if (i > this.Int_0)
				{
					for (int k = 0; k < i - this.Int_0; k++)
					{
						this.ArrayList_0.Add(new ArrayList(this.Int_1));
						((ArrayList)this.ArrayList_0[this.Int_0 + k]).Add(MathHelperClass.Zero);
					}
					this.Int_0 = i;
				}
				((ArrayList)this.ArrayList_0[i - 1])[0] = value;
				return;
			}
			throw new InvalidOperationException("Cannot access multidimensional matrix via single index.");
		}
	}

	// Token: 0x04004622 RID: 17954
	[NonSerialized]
	public ArrayList ArrayList_0;

	// Token: 0x04004623 RID: 17955
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004624 RID: 17956
	[NonSerialized]
	public int Int_1;

	// Token: 0x020025FA RID: 9722
	public enum DefinitenessType
	{
		// Token: 0x0400DEC9 RID: 57033
		PositiveDefinite,
		// Token: 0x0400DECA RID: 57034
		PositiveSemidefinite,
		// Token: 0x0400DECB RID: 57035
		NegativeDefinite,
		// Token: 0x0400DECC RID: 57036
		NegativeSemidefinite,
		// Token: 0x0400DECD RID: 57037
		Indefinite
	}
}
