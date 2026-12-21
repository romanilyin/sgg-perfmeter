using System;
using System.IO;
using NUnit.Framework;

namespace SGG.PerfMeter.Tests.EditMode
{
	public sealed class PerfMeterStorageFreeSpaceTests
	{
		[Test]
		public void WindowsQueriesAnExistingUnicodeDestinationAndRefusesAMissingDirectory()
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				Assert.Ignore("Exercises the Windows destination-folder query.");
			}

			string projectRoot = Path.Combine(Path.GetTempPath(), "sgg-perfmeter-" + Guid.NewGuid().ToString("N"));
			string output = Path.Combine(projectRoot, "nested", "données");
			Directory.CreateDirectory(output);
			try
			{
				Assert.That(PerfMeterStorageFreeSpace.GetAvailableBytes(output), Is.GreaterThanOrEqualTo(0L));
				Assert.Throws<IOException>(() => PerfMeterStorageFreeSpace.GetAvailableBytes(Path.Combine(output, "absent")));
			}
			finally
			{
				Directory.Delete(projectRoot, true);
			}
		}

		[Test]
		public void StorageRefusesInsufficientSpaceBeforeReturningAnArtifactPath()
		{
			string projectRoot = Path.Combine(Path.GetTempPath(), "sgg-perfmeter-" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(projectRoot);
			try
			{
				var memory = new PerfMeterMemorySnapshotStorage(projectRoot);
				Assert.That(memory.TryPrepare(long.MaxValue, out var memoryPath, out _, out var memoryError), Is.False);
				Assert.That(memoryPath, Is.Empty);
				Assert.That(memoryError, Is.EqualTo("insufficient_free_disk_space"));

				var graphics = new PerfMeterGraphicsStateCollectionStorage(projectRoot);
				Assert.That(graphics.TryPrepare(long.MaxValue, out var graphicsPath, out _, out var graphicsError), Is.False);
				Assert.That(graphicsPath, Is.Empty);
				Assert.That(graphicsError, Is.EqualTo("insufficient_free_disk_space"));
				Assert.That(Directory.GetFiles(projectRoot, "*", SearchOption.AllDirectories), Is.Empty);
			}
			finally
			{
				Directory.Delete(projectRoot, true);
			}
		}
	}
}
