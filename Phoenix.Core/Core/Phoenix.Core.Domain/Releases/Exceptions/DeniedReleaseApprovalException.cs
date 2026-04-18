namespace Phoenix.Core.Domain.Releases.Exceptions;

public class DeniedReleaseApprovalException() : Exception("Denied, not all approves are collected");