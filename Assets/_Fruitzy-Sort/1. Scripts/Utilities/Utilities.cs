using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class Utilities
{
    public static string SecondToMinute(int seconds)
    {
        string result = "";
        int minute = (int)(seconds / 60);
        int second = seconds % 60;
        if (second > 59) second = 59;
        
        result = minute.ToString("00") + " : " + second.ToString("00");
        
        return result;
    }
    public static Vector3 ReturnVector3(float x, float y, float z = 0)
    {
        return Vector3.right * x + Vector3.up * y + Vector3.forward * z;
    }

    public static Vector2 ReturnVector2(float x, float y)
    {
        return Vector2.right * x + Vector2.up * y;
    }
    public static List<T> ExtractList<T>(List<T> source, int count)
    {
        List<T> result = new List<T>();
        if (source == null || source.Count == 0 || count <= 0)
        {
            //Debug.LogError("Input list is empty or input count is 0");
            return result; 
        }
        
        // Giới hạn số phần tử lấy ra
        count = Mathf.Clamp(count, 0, source.Count);

        // Lấy X phần tử đầu tiên
        List<T> extracted = source.GetRange(0, count);

        // Xóa những phần tử đã lấy khỏi danh sách gốc
        source.RemoveRange(0, count);

        return extracted;
    }

    public static List<T> ExtractListWithCond<T>(List<T> source, int count, System.Func< T, bool> comparer)
    {
        List<T> result = new List<T>();
        if (source == null || source.Count == 0 || count <= 0)
        {
            //Debug.LogError("Input list is empty or input count is 0");
            return result; 
        }
        
        // Tìm phần tử thỏa comparer
        int index = source.FindIndex(x => comparer(x));
        if (index >= 0)
        {
            result.Add(source[index]);
            source.RemoveAt(index);
            count--; // còn lại số phần tử cần lấy thêm
        }

        if (count > 0 && source.Count > 0)
        {
            count = Mathf.Min(count, source.Count);

            // Lấy thêm count phần tử đầu tiên từ source
            List<T> extra = source.GetRange(0, count);
            result.AddRange(extra);
            source.RemoveRange(0, count);
        }

        return result;
        
    }
    public static List<T> ExtractListWithPair<T>(List<T> source, int count, System.Func<T, T, bool> areEqual, out T pairInstance)
    {
        List<T> result = new List<T>();
        pairInstance = default;
        if (source == null || source.Count == 0 || count <= 0)
        {
            //Debug.LogError("Input list is empty or input count is 0");
            return result;
        }

        bool pairTaken = false;

        // Tìm cặp giống nhau
        for (int i = 0; i < source.Count; i++)
        {
            for (int j = i + 1; j < source.Count; j++)
            {
                if (areEqual(source[i], source[j]))
                {
                    pairInstance = source[i];
                    result.Add(source[i]);
                    result.Add(source[j]);

                    // xóa khỏi list gốc
                    source.RemoveAt(j); // xóa sau trước
                    source.RemoveAt(i);

                    pairTaken = true;
                    break;
                }
            }
            if (pairTaken) break;
        }

        // Nếu còn cần thêm phần tử để đủ count
        int remaining = count - result.Count;
        if (remaining > 0 && source.Count > 0)
        {
            if (pairTaken)
            {
                for (int i = source.Count - 1; i >= 0 && result.Count < count; i--)
                {
                    if (!areEqual(pairInstance, source[i])) // khác cặp ban đầu
                    {
                        result.Add(source[i]);
                        source.RemoveAt(i);
                    }
                }
            }
            else
            {
                int takeCount = Mathf.Min(remaining, source.Count);
                result.AddRange(source.GetRange(0, takeCount));
                source.RemoveRange(0, takeCount);
            }
        }

        return result;
    }
    public static void ShuffleList<T>(List<T> input)
    {
        for (int i = input.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (input[i], input[j]) = (input[j], input[i]);
        }
    }
    public static T ExtractInstance<T>(List<T> list, int index)
    {
        T value = list[index];
        list[index] = list[^1];
        list.RemoveAt(list.Count - 1);
        return value;
    }

    public static T ExtractLastInstance<T>(List<T> list)
    {
        T value = list[^1];
        list.Remove(value);
        return value;
    }
    
    private static System.Random mRandom = new ();
    public static int RandomInt(int min, int max)
    {
        return mRandom.Next(min, max);
    }
    public static float GetMapValue(float value, float floor, float ceiling, float min, float max)
    {
        return Mathf.Lerp(min, max, (value - floor) / (ceiling - floor));
        //return Mathf.Clamp((ceiling == floor) ? 0 : (value - floor) * (max - min) / (ceiling - floor) + min, min, max);
    }

    private static Color color;

    public static void UpdateSprite(SpriteRenderer sr, float alpha)
    {
        color = sr.color;
        color.a = alpha;
        sr.color = color;
    }

    public static void UpdateImage(Image image, float alpha)
    {
        color = image.color;
        color.a = alpha;
        image.color = color;
    }

    public static void UpdateText(TextMeshProUGUI text, float alpha)
    {
        color = text.color;
        color.a = alpha;
        text.color = color;
    }
    #if UNITY_EDITOR
    public static T CreateAsset<T>(string path) where T : ScriptableObject
    {
        T asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        return asset;
    }
    #endif
}
