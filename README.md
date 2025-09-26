<h2>You ever wanted to sit with your bros, braiding rope by the fire, talking about whatever? Well now you can!</h2>
<h3>How to Start Braiding Rope:</h3>
<p>This mod allows you to craft rope in world by first&nbsp;<strong>Shift Right-clicking</strong> a fiber source item onto a loose stone on the ground.</p>
<h3>Fiber Sources:</h3>
<p>Each fiber source has a specific amount of fiber they contribute to the rope. You can add fiber sources to an unfinished rope but&nbsp;<strong>Right-clicking</strong> the block with the item you want to add in your hand.&nbsp;The following are currently implemented fiber sources:</p>
<ul>
<li>dry grass =&gt; 2 fiber.</li>
<li>thatch =&gt; 4 fiber.</li>
<li>cattails =&gt; 10 fiber.</li>
<li>wildvine =&gt; 15 fiber.</li>
<li>flax fibers =&gt; 2 fiber.</li>
<li>flax twine =&gt; 8 fiber.</li>
</ul>
<p>&nbsp;</p>
<p>In total you need 32 fiber to make a single rope. The values are made so that crafting rope this way requires less materials than if crafted in the grid.</p>
<p>This translates to the following amount per rope:</p>
<ul>
<li>16 dry grass</li>
<li>8 thatch</li>
<li>4 cattails</li>
<li>2 wildvines</li>
<li>16 flax fibers</li>
<li>4 flax twine</li>
</ul>
<p>&nbsp;</p>
<p>You can mix any kind of fiber onto the same rope, but adding an item with more fiber than is required to reach 32 fiber will waste the unused fiber.</p>
<h3>Braiding the Rope:</h3>
<p>To create a finished rope item, you must braid the rope on the ground. To do this, the unfinished rope must have enough fiber to complete a step of braiding, and you must <strong>Right-click</strong> with an empty hand and with nothing in your offhand.&nbsp;</p>
<p>By default a rope takes 16 braiding actions to be completed and each action takes 1 second. <strong>You can complete an action in half the time if you are sitting down.</strong></p>
<p>You can change this in the config file located in&nbsp;<strong>ModConfig/ImmersiveRopeConfig.json</strong> to change the amount of seconds it takes to complete a braiding action <strong>("<span style="color: #000000;">secondsPerAction"</span></strong><strong>)</strong> and how many actions it takes to complete a rope item <strong>("<span style="color: #000000;">totalSectionsPerRope</span></strong><strong>").</strong> You can only choose from 32, 16, 8 and 4 actions per rope, or the default 16 is used instead. You also can't change the amount of seconds to a value larger than 10 seconds or else the default 1 second is used instead.</p>
<p>There is also an option to disable grid recipes for crafting rope <strong>("<span style="color: #000000;">disableVannilaRopeRecipes</span></strong><strong>")</strong>, but this is not enabled by default.</p>
<h3>Future Plans:</h3>
<ol>
<li>Adding an animation to the rope braiding action</li>
<li>Adding compatibility with other mods and other fiber sources</li>
</ol>