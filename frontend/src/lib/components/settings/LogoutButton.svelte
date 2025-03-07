<script lang="ts">
	function logout(): void {
		console.log('Logging out...');
	}
</script>

<div class="flex justify-center">
	<button
		class="bg-info hover:bg-accent focus:ring-accent w-64 rounded-lg px-6 py-2 text-lg font-medium text-white transition-all focus:ring-2 focus:outline-none"
		on:click={logout}
	>
		Logout
	</button>
</div>
