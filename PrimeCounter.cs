using System.Collections.Concurrent;

class PrimeCounterContext {
	public int Count;
	public Mutex Mut = new Mutex();
	public BlockingCollection<(int, int)> Queue = new BlockingCollection<(int, int)>();
}

class PrimeCounter {
	const int ChunksFactor = 40;
	int threadCount;

	public PrimeCounter(int threadCount) {
		this.threadCount = threadCount;
	}
	
	bool isPrime(int n) {
		if(n == 2)
			return true;
		for(int i = 2; i < Math.Sqrt(n) + 1; i++) {
			if(n % i == 0)
				return false;
		}
		return true;
	}

	void threadLogic(object? obj) {
		if(obj is PrimeCounterContext ctx) {
			int n = 0;

			foreach((int a, int b) in ctx.Queue.GetConsumingEnumerable()) {
				for(int i = a; i < b; i++) {
					if(isPrime(i))
						n++;
				}
			}

			ctx.Mut.WaitOne();
			ctx.Count += n;
			ctx.Mut.ReleaseMutex();
		}
	}

	public int Count(int a, int b) {
		int jobs = threadCount * ChunksFactor;
		int chunkLength = (b - a) / jobs;
		if(chunkLength == 0)
			throw new ArgumentException("range is very short");

		var ctx = new PrimeCounterContext();
		var threads = new List<Thread>();

		for(int i = 0; i < threadCount; i++) {
			var thread = new Thread(threadLogic);
			threads.Add(thread);
			thread.Start(ctx);
		}

		for(int i = 0; i < jobs; i++) {
			int start = a + (chunkLength * i);
			int end = (i + 1 == jobs ? b : start + chunkLength);

			ctx.Queue.Add((start, end));
		}
		ctx.Queue.CompleteAdding();

		foreach(var thread in threads) {
			thread.Join();
		}

		return ctx.Count;
	}
}
