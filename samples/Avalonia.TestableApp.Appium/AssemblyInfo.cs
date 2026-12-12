using Xunit;

// Appium drives the one desktop, so these tests never run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]