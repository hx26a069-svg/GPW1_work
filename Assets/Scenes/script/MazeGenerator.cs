using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    public enum DiagonalPair
    {
        BottomLeftToTopRight, // 左下スタート → 右上ゴール
        TopLeftToBottomRight  // 左上スタート → 右下ゴール
    }

    [Header("迷路のサイズ設定")]
    public int gridSize = 21;          // 奇数を推奨（広い迷路にするなら 21〜25）
    public float cellSize = 5.5f;      // 通路1マスの幅
    public float wallHeight = 3.5f;    // 壁の高さ

    [Header("難易度・固定シード")]
    public int mazeSeed = 20261225;    // 同じ数字なら毎回同じ迷路（変更すると別パターン）
    [Range(0f, 0.2f)]
    public float extraLoopChance = 0.03f; // 0で一本道寄り、少し上げると鬼の回り込みが増える

    [Header("スタート・ゴール配置（対角線）")]
    public DiagonalPair diagonalPair = DiagonalPair.BottomLeftToTopRight;

    [Header("マテリアル（空でもOK）")]
    public Material floorMaterial;
    public Material wallMaterial;
    public Material goalMaterial;

    [Header("ゴール設定")]
    public bool spawnGoal = true;

    [Header("ゴール光の柱設定")]
    public bool spawnGoalLightBeam = true;
    public float beamHeight = 24f;     // 柱全体の高さ
    public float beamRadius = 0.45f;   // 柱の太さ（Goal基準のスケール）
    public Color beamColor = new Color(1f, 0.92f, 0.35f, 0.55f); // 黄色っぽい半透明

    // 1 = 壁, 0 = 通路, 2 = スタート, 3 = ゴール
    private int[,] layout;
    private Vector2Int startCell;
    private Vector2Int goalCell;

    void Awake()
    {
        // エディタ上で生成＆NavMesh Bake済みなら、再生時は作り直さない
    }

    public Vector3 GetStartWorldPosition(float yOffset = 0.5f)
    {
        int size = Mathf.Max(11, gridSize);
        if (size % 2 == 0) size += 1;
        Vector2Int cell = (startCell == default) ? GetStartCell(size) : startCell;
        return transform.TransformPoint(new Vector3(cell.y * cellSize, yOffset, cell.x * cellSize));
    }

    public Vector3 GetGoalWorldPosition(float yOffset = 1.5f)
    {
        int size = Mathf.Max(11, gridSize);
        if (size % 2 == 0) size += 1;
        Vector2Int cell = (goalCell == default) ? GetGoalCell(size) : goalCell;
        return transform.TransformPoint(new Vector3(cell.y * cellSize, yOffset, cell.x * cellSize));
    }

    [ContextMenu("エディタ上で迷路を生成")]
    public void GenerateMaze()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        int size = Mathf.Max(11, gridSize);
        if (size % 2 == 0) size += 1; // 壁と通路を綺麗に噛み合わせるため奇数化

        layout = BuildMazeLayout(size, mazeSeed, extraLoopChance);

        int rows = layout.GetLength(0);
        int cols = layout.GetLength(1);

        // 床
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "MazeFloor";
        floor.transform.SetParent(transform);
        floor.transform.localScale = new Vector3(cols * cellSize, 0.5f, rows * cellSize);
        floor.transform.localPosition = new Vector3(
            (cols - 1) * cellSize * 0.5f,
            -0.25f,
            (rows - 1) * cellSize * 0.5f
        );
        if (floorMaterial != null)
        {
            floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;
        }

        // 壁とゴール
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 pos = new Vector3(c * cellSize, 0f, r * cellSize);

                if (layout[r, c] == 1)
                {
                    GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = $"Wall_{r}_{c}";
                    wall.transform.SetParent(transform);
                    wall.transform.localScale = new Vector3(cellSize, wallHeight, cellSize);
                    wall.transform.localPosition = pos + new Vector3(0f, wallHeight * 0.5f, 0f);
                    if (wallMaterial != null)
                    {
                        wall.GetComponent<Renderer>().sharedMaterial = wallMaterial;
                    }
                }
                else if (layout[r, c] == 3 && spawnGoal)
                {
                    GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    goal.name = "Goal";
                    goal.transform.SetParent(transform);
                    goal.transform.localScale = new Vector3(cellSize * 0.5f, 3f, cellSize * 0.5f);
                    goal.transform.localPosition = pos + new Vector3(0f, 1.5f, 0f);

                    BoxCollider col = goal.GetComponent<BoxCollider>();
                    col.isTrigger = true;

                    Renderer renderer = goal.GetComponent<Renderer>();
                    if (goalMaterial != null)
                    {
                        renderer.sharedMaterial = goalMaterial;
                    }
                    else
                    {
                        Material mat = new Material(Shader.Find("Standard"));
                        mat.color = new Color(0.9f, 0.2f, 0.2f, 0.9f);
                        renderer.sharedMaterial = mat;
                    }

                    // 光の柱（上からでも視認しやすくする目印）
                    if (spawnGoalLightBeam)
                    {
                        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        beam.name = "GoalLightBeam";
                        beam.transform.SetParent(goal.transform);
                        beam.transform.localPosition = new Vector3(0f, beamHeight * 0.5f, 0f);
                        beam.transform.localScale = new Vector3(beamRadius, beamHeight * 0.5f, beamRadius);

                        Collider beamCol = beam.GetComponent<Collider>();
                        if (beamCol != null)
                        {
                            DestroyImmediate(beamCol);
                        }

                        Renderer beamRenderer = beam.GetComponent<Renderer>();
                        Material beamMat = new Material(Shader.Find("Standard"));
                        beamMat.color = beamColor;
                        beamMat.SetFloat("_Mode", 3); // Transparent
                        beamMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                        beamMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                        beamMat.SetInt("_ZWrite", 0);
                        beamMat.DisableKeyword("_ALPHATEST_ON");
                        beamMat.EnableKeyword("_ALPHABLEND_ON");
                        beamMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                        beamMat.renderQueue = 3000;
                        beamRenderer.sharedMaterial = beamMat;
                    }
                }
            }
        }
    }

    private Vector2Int GetStartCell(int size)
    {
        return diagonalPair == DiagonalPair.BottomLeftToTopRight
            ? new Vector2Int(size - 2, 1)
            : new Vector2Int(1, 1);
    }

    private Vector2Int GetGoalCell(int size)
    {
        return diagonalPair == DiagonalPair.BottomLeftToTopRight
            ? new Vector2Int(1, size - 2)
            : new Vector2Int(size - 2, size - 2);
    }

    private int[,] BuildMazeLayout(int size, int seed, float loopChance)
    {
        int[,] grid = new int[size, size];
        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                grid[r, c] = 1;
            }
        }

        System.Random rng = new System.Random(seed);

        startCell = GetStartCell(size);
        goalCell = GetGoalCell(size);

        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        grid[startCell.x, startCell.y] = 0;
        stack.Push(startCell);

        Vector2Int[] dirs =
        {
            new Vector2Int(-2, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, -2),
            new Vector2Int(0, 2)
        };

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<Vector2Int> candidates = new List<Vector2Int>();

            foreach (Vector2Int d in dirs)
            {
                int nr = current.x + d.x;
                int nc = current.y + d.y;
                if (nr > 0 && nr < size - 1 && nc > 0 && nc < size - 1 && grid[nr, nc] == 1)
                {
                    candidates.Add(d);
                }
            }

            if (candidates.Count > 0)
            {
                Vector2Int chosen = candidates[rng.Next(candidates.Count)];
                int midR = current.x + chosen.x / 2;
                int midC = current.y + chosen.y / 2;
                int nextR = current.x + chosen.x;
                int nextC = current.y + chosen.y;

                grid[midR, midC] = 0;
                grid[nextR, nextC] = 0;
                stack.Push(new Vector2Int(nextR, nextC));
            }
            else
            {
                stack.Pop();
            }
        }

        // 少しだけ抜け道を開けると、行き止まりで詰みにくくしつつ鬼の心理戦が増える
        if (loopChance > 0f)
        {
            for (int r = 1; r < size - 1; r++)
            {
                for (int c = 1; c < size - 1; c++)
                {
                    if (grid[r, c] == 1 && rng.NextDouble() < loopChance)
                    {
                        bool horizontalBridge = grid[r, c - 1] == 0 && grid[r, c + 1] == 0;
                        bool verticalBridge = grid[r - 1, c] == 0 && grid[r + 1, c] == 0;
                        if (horizontalBridge || verticalBridge)
                        {
                            grid[r, c] = 0;
                        }
                    }
                }
            }
        }

        grid[startCell.x, startCell.y] = 2;
        if (spawnGoal)
        {
            grid[goalCell.x, goalCell.y] = 3;
        }

        return grid;
    }
}