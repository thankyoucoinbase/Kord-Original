"""Run a program with a memory limit per process (Windows job object). Everything it starts has the same limit and
ends when this script ends. On other systems the program runs without a limit.

Usage: python -I Tools/Build/memory_cap.py <GB> <program> [arguments]
"""
import ctypes
import os
import subprocess
import sys
from ctypes import wintypes

PROCESS_MEMORY, KILL_ON_CLOSE, EXTENDED_LIMITS = 0x100, 0x2000, 9


class Basic(ctypes.Structure):
    _fields_ = [("per_process_time", ctypes.c_int64), ("per_job_time", ctypes.c_int64), ("flags", wintypes.DWORD),
                ("min_set", ctypes.c_size_t), ("max_set", ctypes.c_size_t), ("active", wintypes.DWORD),
                ("affinity", ctypes.c_size_t), ("priority", wintypes.DWORD), ("scheduling", wintypes.DWORD)]


class Extended(ctypes.Structure):
    _fields_ = [("basic", Basic), ("io", ctypes.c_uint64 * 6), ("process_memory", ctypes.c_size_t),
                ("job_memory", ctypes.c_size_t), ("peak_process", ctypes.c_size_t), ("peak_job", ctypes.c_size_t)]


def cap(gb):
    """Put this process, and so its children, in a job with the limit."""
    k = ctypes.WinDLL("kernel32", use_last_error=True)
    k.CreateJobObjectW.restype = wintypes.HANDLE
    k.CreateJobObjectW.argtypes = [ctypes.c_void_p, wintypes.LPCWSTR]
    k.GetCurrentProcess.restype = wintypes.HANDLE
    k.SetInformationJobObject.argtypes = [wintypes.HANDLE, ctypes.c_int, ctypes.c_void_p, wintypes.DWORD]
    k.AssignProcessToJobObject.argtypes = [wintypes.HANDLE, wintypes.HANDLE]
    job = k.CreateJobObjectW(None, None)
    info = Extended()
    info.basic.flags = PROCESS_MEMORY | KILL_ON_CLOSE
    info.process_memory = int(gb * (1 << 30))
    if not (job and k.SetInformationJobObject(job, EXTENDED_LIMITS, ctypes.byref(info), ctypes.sizeof(info))
            and k.AssignProcessToJobObject(job, k.GetCurrentProcess())):
        raise ctypes.WinError(ctypes.get_last_error())


if __name__ == "__main__":
    if len(sys.argv) < 3:
        sys.exit(__doc__)
    if os.name == "nt":
        cap(float(sys.argv[1]))
    sys.exit(subprocess.run(sys.argv[2:]).returncode)
