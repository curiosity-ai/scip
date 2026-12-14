using Xunit;

// Kernel switches are per environment now (KernelOptions), but TypeChecker.Stats and the memory governor are still
// process-wide, so with xUnit's
// default parallelism one test can observe another's setting and fail for a reason that has nothing to do with it.
// The suite runs in about ten seconds; serializing it costs nothing and removes the whole class of flake.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
