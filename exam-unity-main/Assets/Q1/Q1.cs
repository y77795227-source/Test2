using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
界面上有三个输入框，分别对应 X,Y,Z 的值，请实现 {@link Q1.onGenerateBtnClick} 函数，生成一个 10 × 10 的可控随机矩阵，并显示到界面上，矩阵要求如下：
1. {@link COLORS} 中预定义了 5 种颜色
2. 每个点可选 5 种颜色中的 1 种
3. 按照从左到右，从上到下的顺序，依次为每个点生成颜色，(0, 0)为左上⻆点，(9, 9)为右下⻆点，(0, 9)为右上⻆点
4. 点(0, 0)随机在 5 种颜色中选取
5. 其他各点的颜色计算规则如下，设目标点坐标为(m, n）：
    a. (m, n - 1)所属颜色的概率为基准概率加 X%
    b. (m - 1, n)所属颜色的概率为基准概率加 Y%
    c. 如果(m, n - 1)和(m - 1, n)同色，则该颜色的概率为基准概率加 Z%
    d. 其他颜色平分剩下的概率
*/

public class Q1 : MonoBehaviour
{
    private static readonly Color[] COLORS = new Color[]
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        new Color(1f, 0.5f, 0f) // Orange
    };

    // 每个格子的大小
    //private const float GRID_ITEM_SIZE = 75f;

    private const int BASE_PROB = 20;

    [SerializeField]
    private InputField xInputField = null;

    [SerializeField]
    private InputField yInputField = null;

    [SerializeField]
    private InputField zInputField = null;

    [SerializeField]
    private Transform gridRootNode = null;

    [SerializeField]
    private GameObject gridItemPrefab = null;

    Dictionary<Vector2Int, int> colorDic = new Dictionary<Vector2Int, int>();
    private int xValue;
    private int yValue;
    private int zValue;

    public void OnGenerateBtnClick()
    {
        if (!CheckInuutIsOK())
        {
            Debug.LogError("input is not ok");
            return;
        }

        colorDic.Clear();

        for (int i = 0; i < 100; i++)
        {
            GameObject go = null;
            if (gridRootNode.childCount > i)
            {
                go = gridRootNode.GetChild(i).gameObject;
            }
            else
            {
                go = GameObject.Instantiate(gridItemPrefab);
                go.transform.SetParent(gridRootNode);
            }
            
            var color = GetColor(i % 10, i / 10);
            go.GetComponent<Image>().color = COLORS[color];

            colorDic.Add(new Vector2Int(i % 10, i / 10), color);
        }
    }

    private bool CheckInuutIsOK()
    {
        return CheckEachInput(xInputField, out xValue) && CheckEachInput(yInputField, out yValue) && CheckEachInput(zInputField, out zValue);
    }

    private bool CheckEachInput(InputField inputField,out int value)
    {
        value = 0;
        string inputText = inputField.text.Trim();
        if (string.IsNullOrEmpty(inputText))
        {
            return false;
        }
        if (int.TryParse(inputText, out int intValue))
        {
            value = intValue;
            return true;
        }
        else
        {
            return false;
        }
    }

    private int GetColor(int x, int y)
    {
        if(x == 0 && y == 0)
        {
            int random = Random.Range(0, 5);
            return random;
        }
        Dictionary<int, int> prob = new Dictionary<int, int>();
        Vector2Int beforeCell = new Vector2Int(x, y - 1);
        Vector2Int upCell = new Vector2Int(x - 1, y);
        if (colorDic.ContainsKey(beforeCell) && colorDic.ContainsKey(upCell))//判c
        {
            if(colorDic[beforeCell] == colorDic[upCell])
            {
                prob.Add(colorDic[beforeCell], Mathf.Clamp(BASE_PROB + zValue, 0, 100));
                return ComputeColor(prob);
            }
        }
        if (colorDic.ContainsKey(beforeCell))
        {
            prob.Add(colorDic[beforeCell], Mathf.Clamp(BASE_PROB + xValue, 0, 100));
        }
        if (colorDic.ContainsKey(upCell))
        {
            prob.Add(colorDic[upCell], Mathf.Clamp(BASE_PROB + yValue, 0, 100));
        }
        return ComputeColor(prob);
    }

    private int ComputeColor(Dictionary<int,int> prob)
    {
        int total = 0;
        int count = 0;
        foreach(var item in prob)
        {
            total += item.Value;
            count++;
        }
        int otherProb = (100 - total) / (5 - count);

        int random = Random.Range(0, 100);
        int addNum = 0;
        for(int i = 0; i < 4; i++)
        {
            if (!prob.ContainsKey(i))
            {
                addNum += otherProb;
            }
            else
            {
                addNum += prob[i];
            }
            if(random < addNum)
            {
                return i;
            }
        }
        return 4;
    }
}
