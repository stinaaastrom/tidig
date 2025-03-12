<script lang="ts">
	import MobileTask from './mobiletask/MobileTask.svelte';
	import type { PageProps } from './$types';
	import DesktopTask from './desktoptask/DesktopTask.svelte';

	let { data }: PageProps = $props();
</script>

<!-- Mobile view-->
<div class="block sm:hidden">
	<MobileTask tasks={data.tasks}></MobileTask>
</div>
<!-- Desktop view-->
<div class="hidden sm:block">
	<DesktopTask tasks={data.tasks}></DesktopTask>
</div>
