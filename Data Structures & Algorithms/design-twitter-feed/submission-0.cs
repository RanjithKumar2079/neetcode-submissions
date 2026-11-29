public class Twitter {
    private sealed class TweetNode {
        public readonly int TweetId;
        public readonly int Time;
        public readonly TweetNode Next;

        public TweetNode(int tweetId, int time, TweetNode next) {
            TweetId = tweetId;
            Time = time;
            Next = next;
        }
    }

    private int _timestamp;
    private readonly Dictionary<int, TweetNode> _tweetsByUser = new();
    private readonly Dictionary<int, HashSet<int>> _following = new();

    public Twitter() {
        _timestamp = 0;
    }

    public void PostTweet(int userId, int tweetId) {
        int time = _timestamp++;
        TweetNode currentHead;
        _tweetsByUser.TryGetValue(userId, out currentHead);
        _tweetsByUser[userId] = new TweetNode(tweetId, time, currentHead);
    }

    public List<int> GetNewsFeed(int userId) {
        var result = new List<int>(10);

        // Max-heap ordered by most recent timestamp first.
        var maxHeap =
            new PriorityQueue<TweetNode, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        var candidates = new HashSet<int> { userId };
        HashSet<int> followees;
        if (_following.TryGetValue(userId, out followees)) {
            foreach (int followeeId in followees) {
                candidates.Add(followeeId);
            }
        }

        foreach (int uid in candidates) {
            TweetNode head;
            if (_tweetsByUser.TryGetValue(uid, out head)) {
                maxHeap.Enqueue(head, head.Time);
            }
        }

        while (maxHeap.Count > 0 && result.Count < 10) {
            TweetNode latest = maxHeap.Dequeue();
            result.Add(latest.TweetId);

            if (latest.Next != null) {
                maxHeap.Enqueue(latest.Next, latest.Next.Time);
            }
        }

        return result;
    }

    public void Follow(int followerId, int followeeId) {
        if (followerId == followeeId) {
            return;
        }

        HashSet<int> followees;
        if (!_following.TryGetValue(followerId, out followees)) {
            followees = new HashSet<int>();
            _following[followerId] = followees;
        }

        followees.Add(followeeId);
    }

    public void Unfollow(int followerId, int followeeId) {
        if (followerId == followeeId) {
            return;
        }

        HashSet<int> followees;
        if (_following.TryGetValue(followerId, out followees)) {
            followees.Remove(followeeId);
        }
    }
}
