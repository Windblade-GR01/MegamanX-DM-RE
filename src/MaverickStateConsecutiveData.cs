namespace MMXOnline;

public class MaverickStateConsecutiveData
{
	public int consecutiveCount;

	public int maxConsecutiveCount;

	public float consecutiveDelay;

	public MaverickStateConsecutiveData(int consecutiveCount, int maxConsecutiveCount, float consecutiveDelay)
	{
		this.consecutiveCount = consecutiveCount;
		this.maxConsecutiveCount = maxConsecutiveCount;
		this.consecutiveDelay = consecutiveDelay;
	}

	public bool isOver()
	{
		return consecutiveCount >= maxConsecutiveCount - 1;
	}
}
