<script lang="ts">
	function logout(): void {
		console.log('Logging out...');
	}
</script>

<div class="flex justify-center">
	<button class="btn btn-dash btn-error w-64" on:click={logout}> Logout </button>
</div>
