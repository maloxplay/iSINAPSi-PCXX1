using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace ISinapsiPCXX1;

internal static class TaskSchedulerCom
{
	private const int TASK_CREATE_OR_UPDATE = 6;

	private const int TASK_LOGON_PASSWORD = 1;

	private const int TASK_LOGON_SERVICE_ACCOUNT = 5;

	private const int TASK_ENUM_HIDDEN = 1;

	private static dynamic Service()
	{
		dynamic val = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service") ?? throw new InvalidOperationException("Utilità di pianificazione non disponibile"));
		val.Connect();
		return val;
	}

	private static dynamic? Folder(dynamic svc, bool create)
	{
		try
		{
			return svc.GetFolder("\\iSINAPSi\\PCXX1");
		}
		catch (COMException) when (create)
		{
			dynamic folder = svc.GetFolder("\\");
			dynamic val;
			try
			{
				val = svc.GetFolder("\\iSINAPSi");
			}
			catch (COMException)
			{
				val = folder.CreateFolder("iSINAPSi");
			}
			return val.CreateFolder("PCXX1");
		}
		catch (COMException)
		{
			return null;
		}
		catch (FileNotFoundException)
		{
			return null;
		}
	}

	public static List<FixedTask> List()
	{
		List<FixedTask> list = new List<FixedTask>();
		dynamic val = Service();
		dynamic val2 = TaskSchedulerCom.Folder(val, false);
		if (val2 == null)
		{
			return list;
		}
		foreach (dynamic task in val2.GetTasks(1))
		{
			FixedTask fixedTask = new FixedTask();
			fixedTask.Name = task.Name;
			fixedTask.Path = task.Path;
			FixedTask fixedTask2 = fixedTask;
			try
			{
				fixedTask2.Xml = task.Xml;
			}
			catch
			{
			}
			try
			{
				fixedTask2.Enabled = task.Enabled;
				fixedTask2.State = task.State;
			}
			catch
			{
			}
			try
			{
				fixedTask2.LastRun = task.LastRunTime;
				fixedTask2.NextRun = task.NextRunTime;
				fixedTask2.LastResult = task.LastTaskResult;
			}
			catch
			{
			}
			fixedTask2.Managed = Pianificazione.IsManaged(fixedTask2.Xml);
			try
			{
				fixedTask2.Job = Pianificazione.ParseXml(fixedTask2.Name, fixedTask2.Xml);
			}
			catch
			{
			}
			fixedTask2.ExeMissing = Pianificazione.IsOrphan(managed: true, fixedTask2.Job.Exe, File.Exists);
			list.Add(fixedTask2);
			Marshal.FinalReleaseComObject(task);
		}
		return list.OrderBy<FixedTask, string>((FixedTask x) => x.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	public static void Register(Pianificazione.Job j, string? password)
	{
		string text = Pianificazione.BuildXml(j);
		dynamic val = Service();
		dynamic val2 = TaskSchedulerCom.Folder(val, true);
		if (j.IsSystem)
		{
			val2.RegisterTask(j.Name, text, 6, "SYSTEM", null, 5, null);
		}
		else
		{
			val2.RegisterTask(j.Name, text, 6, j.Account, password, 1, null);
		}
	}

	private static dynamic GetTask(string name)
	{
		return Service().GetFolder("\\iSINAPSi\\PCXX1").GetTask(name);
	}

	public static void SetEnabled(string name, bool enabled)
	{
		dynamic task = GetTask(name);
		task.Enabled = enabled;
	}

	public static void RunNow(string name)
	{
		dynamic task = GetTask(name);
		task.Run(null);
	}

	public static void Delete(string name)
	{
		dynamic val = Service();
		dynamic val2 = TaskSchedulerCom.Folder(val, false);
		if (val2 != null)
		{
			val2.DeleteTask(name, 0);
		}
	}

	public static void DeleteFolderIfEmpty()
	{
		dynamic val = Service();
		dynamic val2 = TaskSchedulerCom.Folder(val, false);
		if ((val2 == null) || ((val2.GetTasks(1).Count > 0 || val2.GetFolders(0).Count > 0) ? true : false))
		{
			return;
		}
		dynamic folder = val.GetFolder("\\iSINAPSi");
		folder.DeleteFolder("PCXX1", 0);
		try
		{
			if (folder.GetTasks(1).Count == 0 && folder.GetFolders(0).Count == 0)
			{
				val.GetFolder("\\").DeleteFolder("iSINAPSi", 0);
			}
		}
		catch
		{
		}
	}
}
