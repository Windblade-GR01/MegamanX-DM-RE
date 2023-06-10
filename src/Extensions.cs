using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using SFML.System;

namespace MMXOnline;

public static class Extensions
{
	private static Random rng = new Random();

	public static Point toPoint(this Vector2f vector2f)
	{
		return new Point(vector2f.X, vector2f.Y);
	}

	public static T GetRandomItem<T>(this IList<T> list)
	{
		if (list.Count == 0)
		{
			return default(T);
		}
		int randomIndex = Helpers.randomRange(0, list.Count - 1);
		return list[randomIndex];
	}

	public static string SplitPopJoin(this string str, char delim)
	{
		List<string> pieces = str.Split(delim).ToList();
		pieces.Pop();
		return string.Join(delim, pieces);
	}

	public static T PopFirst<T>(this List<T> list)
	{
		if (list.Count == 0)
		{
			return default(T);
		}
		T result = list[0];
		list.RemoveAt(0);
		return result;
	}

	public static T Pop<T>(this List<T> list)
	{
		if (list.Count == 0)
		{
			return default(T);
		}
		T result = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return result;
	}

	public static List<T> Shuffle<T>(this List<T> list)
	{
		List<T> newList = new List<T>(list);
		int j = newList.Count;
		while (j > 1)
		{
			j--;
			int i = rng.Next(j + 1);
			T value = newList[i];
			newList[i] = newList[j];
			newList[j] = value;
		}
		return newList;
	}

	public static string RemovePrefix(this string s, string prefix)
	{
		if (s == null || s.Length < prefix.Length)
		{
			return s;
		}
		return s.Substring(prefix.Length);
	}

	public static string Truncate(this string s, int maxLength)
	{
		if (s.Length <= maxLength)
		{
			return s;
		}
		return s.Substring(0, maxLength) + "...";
	}

	/*
	public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key)
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			return default(TValue);
		}
		return value;
	}
	*/

	public static TValue GetValueOrCreate<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
	{
		if (dictionary.ContainsKey(key))
		{
			return dictionary[key];
		}
		dictionary[key] = defaultValue;
		return dictionary[key];
	}

	public static bool IsValidIpAddress(this string ipAddressString)
	{
		if (string.IsNullOrEmpty(ipAddressString))
		{
			return false;
		}
		IPAddress address;
		return IPAddress.TryParse(ipAddressString, out address);
	}

	public static bool IsNullOrEmpty<T>(this ICollection<T> array)
	{
		if (array != null)
		{
			return array.Count == 0;
		}
		return true;
	}

	public static bool HasDuplicates<T>(this IEnumerable<T> enumerable)
	{
		HashSet<T> knownKeys = new HashSet<T>();
		return enumerable.Any((T item) => !knownKeys.Add(item));
	}

	public static bool InRange<T>(this List<T> array, int index)
	{
		if (index >= 0)
		{
			return index < array.Count;
		}
		return false;
	}

	public static bool InRange<T>(this T[] array, int index)
	{
		if (index >= 0)
		{
			return index < array.Length;
		}
		return false;
	}

	public static Actor actor(this IDamagable damagable)
	{
		return damagable as Actor;
	}

	public static void SendStringMessage(this TcpClient client, string message, NetworkStream networkStream)
	{
		byte[] messageBytes = Encoding.ASCII.GetBytes(message);
		client.SendMessage(messageBytes, networkStream);
	}

	public static void SendMessage(this TcpClient client, byte[] messageBytes, NetworkStream networkStream)
	{
		int length = messageBytes.Length;
		byte[] lengthBytes = BitConverter.GetBytes(length);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(lengthBytes);
		}
		networkStream.Write(lengthBytes, 0, lengthBytes.Length);
		networkStream.Write(messageBytes, 0, length);
	}

	public static string ReadStringMessage(this TcpClient client, NetworkStream networkStream)
	{
		byte[] messageBytes = client.ReadMessage(networkStream);
		return Encoding.ASCII.GetString(messageBytes);
	}

	public static byte[] ReadMessage(this TcpClient client, NetworkStream networkStream)
	{
		byte[] lengthBytes = ReadBytes(4, networkStream);
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse(lengthBytes);
		}
		return ReadBytes(BitConverter.ToInt32(lengthBytes, 0), networkStream);
	}

	private static byte[] ReadBytes(int count, NetworkStream networkStream)
	{
		byte[] bytes = new byte[count];
		int r;
		for (int readCount = 0; readCount < count; readCount += r)
		{
			int left = count - readCount;
			r = networkStream.Read(bytes, readCount, left);
			if (r == 0)
			{
				throw new Exception("Lost Connection during read");
			}
		}
		return bytes;
	}
}
