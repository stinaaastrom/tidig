<script lang="ts">
	import '../app.css';
	let { children } = $props();
</script>
<!-- 
<header class="p-4">
	<a class="p-2 bg-green-500 rounded-lg" href="/report">Report</a>
	<a class="p-2 bg-green-500 rounded-lg" href="/reports">Reports</a>
</header> -->
<main>
	{@render children()}
</main>
